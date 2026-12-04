using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model;

// Only the authenticated webhook adapter produces these observations. No public write route.
public sealed record OutcomeBalance(string Id, string Kind, string Currency, long Amount, long Fee, long Net);
public sealed record OutcomeObservation(string ProviderScope, string EventId, string PayloadHash, long OccurredAt,
    string Kind, string ObjectId, string IntentId, string ChargeId, string Currency, string Status,
    long? Captured, OutcomeBalance[] Balances, bool BalanceComplete);
public sealed record OutcomeEnvelope(OutcomeObservation Observation, long ReceivedAt);
public sealed record OutcomeBinding(string Runway, string Organization, string Campaign, string Transaction,
    string Session, string ProviderScope, string IntentId, string ChargeId, long CreatedAt,
    long Principal, long Tip, long Cover, string Currency);
public sealed record OutcomeWindow(string Runway, string Organization, string Campaign, long Start, long End, long AsOf);

public static class VerifiedOutcome
{
    public const string Version = "verified-outcomes-v1";
    public static string Hash(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
    public static string Canonical(object value) => JsonConvert.SerializeObject(value, Formatting.None);
    public static bool Id(string value) => Regex.IsMatch(value ?? "", "^[A-Za-z0-9_-]{1,128}$");
    public static bool Provider(string value) => Regex.IsMatch(value ?? "", "^(dev|development|prod)#stripe#acct_[A-Za-z0-9_]{1,123}#platform$");
    public static void Validate(OutcomeObservation observation)
    {
        if (observation != null && (
            observation.Kind == "charge" && (observation.ObjectId != observation.ChargeId || !observation.ObjectId.StartsWith("ch_")) ||
            observation.Kind == "intent" && (observation.ObjectId != observation.IntentId || !observation.ObjectId.StartsWith("pi_")) ||
            observation.Kind == "refund" && !observation.ObjectId.StartsWith("re_") ||
            observation.Kind == "dispute" && !observation.ObjectId.StartsWith("du_") ||
            observation.IntentId != "" && !observation.IntentId.StartsWith("pi_") || observation.ChargeId != "" && !observation.ChargeId.StartsWith("ch_")))
            throw new InvalidOperationException("Invalid provider object relationship.");
        if (observation == null || !Provider(observation.ProviderScope) || !Id(observation.EventId) || !observation.EventId.StartsWith("evt_") ||
            !Regex.IsMatch(observation.PayloadHash ?? "", "^[a-f0-9]{64}$") || observation.OccurredAt <= 0 || observation.OccurredAt > 253402300799 ||
            !Id(observation.ObjectId) || observation.Kind is not ("intent" or "charge" or "refund" or "dispute") ||
            (observation.IntentId != "" && !Id(observation.IntentId)) || (observation.ChargeId != "" && !Id(observation.ChargeId)) ||
            observation.Balances == null || observation.Balances.Length > 10 || observation.Captured < 0 ||
            observation.Balances.Any(b => b == null || !Id(b.Id) || !b.Id.StartsWith("txn_") || b.Kind is not ("capture" or "refund" or "refund_reversal" or "dispute") ||
                (decimal)b.Amount - b.Fee != b.Net)) throw new InvalidOperationException("Invalid normalized observation.");
    }

    // Explicit as-of and immutable input digest make reruns reproducible, including late arrivals.
    public static JObject Project(OutcomeWindow window, IEnumerable<OutcomeEnvelope> evidence, IEnumerable<OutcomeBinding> bindingInput)
    {
        DonationMeasurement.Scope(window.Runway, window.Organization, window.Campaign);
        if (window.Start < 0 || window.Start >= window.End || window.End > window.AsOf || window.AsOf > 253402300799)
            throw new ArgumentException("Invalid outcome window.");
        var all = evidence.ToArray(); var bindings = bindingInput.ToArray();
        if (all.Length > 10000 || bindings.Length > 10000) throw new InvalidOperationException("Outcome manifest limit exceeded.");
        foreach (var envelope in all) {
            Validate(envelope.Observation);
            if (!envelope.Observation.ProviderScope.StartsWith(window.Runway + "#", StringComparison.Ordinal) || envelope.ReceivedAt <= 0)
                throw new InvalidOperationException("Evidence scope mismatch.");
        }
        foreach (var binding in bindings) {
            if (binding.Runway != window.Runway || binding.Organization != window.Organization || binding.Campaign != window.Campaign ||
                !Provider(binding.ProviderScope) || !binding.ProviderScope.StartsWith(window.Runway + "#", StringComparison.Ordinal) ||
                !Id(binding.Transaction) || !Id(binding.Session) || binding.CreatedAt <= 0 || binding.Principal <= 0 || binding.Tip < 0 || binding.Cover < 0 ||
                (binding.IntentId == "" && binding.ChargeId == "") || (binding.IntentId != "" && !Id(binding.IntentId)) || (binding.ChargeId != "" && !Id(binding.ChargeId)))
                throw new InvalidOperationException("Invalid server binding or scope.");
        }
        // Detect collisions before selecting a time window. Never select a convenient winner.
        foreach (var group in all.GroupBy(x => (x.Observation.ProviderScope, x.Observation.EventId)))
            if (group.Select(x => Canonical(x.Observation)).Distinct().Count() != 1) throw new InvalidOperationException("Conflicting provider event.");
        foreach (var group in bindings.GroupBy(x => x.Transaction))
            if (group.Select(Canonical).Distinct().Count() != 1) throw new InvalidOperationException("Conflicting transaction ownership.");
        bindings = bindings.Distinct().OrderBy(x => x.Transaction, StringComparer.Ordinal).ToArray();
        var selected = all.Where(x => x.ReceivedAt <= window.AsOf && x.Observation.OccurredAt <= window.AsOf)
            .GroupBy(x => (x.Observation.ProviderScope, x.Observation.EventId)).Select(g => g.OrderBy(x => x.ReceivedAt).First())
            .OrderBy(x => x.Observation.ProviderScope, StringComparer.Ordinal).ThenBy(x => x.Observation.EventId, StringComparer.Ordinal).ToArray();
        var observations = selected.Select(x => x.Observation).ToArray();
        foreach (var entity in observations.GroupBy(x=>(x.ProviderScope,x.Kind,x.ObjectId))) {
            if(entity.Select(x=>x.IntentId).Where(x=>x!="").Distinct().Count()>1 ||
                entity.Select(x=>x.ChargeId).Where(x=>x!="").Distinct().Count()>1 ||
                entity.Select(x=>x.Currency).Where(x=>x!="").Distinct().Count()>1)
                throw new InvalidOperationException("Conflicting provider object association.");
        }
        foreach (var chargeGroup in observations.Where(x=>x.ChargeId!="").GroupBy(x=>(x.ProviderScope,x.ChargeId)))
            if(chargeGroup.Select(x=>x.IntentId).Where(x=>x!="").Distinct().Count()>1)
                throw new InvalidOperationException("Charge has conflicting payment intents.");
        foreach (var financialIdentity in observations.SelectMany(o=>o.Balances.Select(b=>new {o.ProviderScope,o.ChargeId,Balance=b})).GroupBy(x=>(x.ProviderScope,x.Balance.Id)))
            if(financialIdentity.Select(x=>(x.ChargeId,x.Balance)).Distinct().Count()>1)
                throw new InvalidOperationException("Conflicting financial identity or owner.");
        var reasons = new SortedDictionary<string, int>(StringComparer.Ordinal);
        void Missing(string reason) => reasons[reason] = reasons.GetValueOrDefault(reason) + 1;
        int donations = 0, pending = 0, failed = 0, unresolved = 0, multiple = 0;
        long principal = 0, tips = 0, cover = 0, captured = 0;
        var used = new HashSet<(string, string)>();
        var ledger = new Dictionary<(string, string), OutcomeBalance>();
        var balanceOwners = new Dictionary<(string,string),string>();
        bool balancesComplete = true;
        foreach (var binding in bindings.Where(x => x.CreatedAt >= window.Start && x.CreatedAt < window.End)) {
            var owned = observations.Where(x => x.ProviderScope == binding.ProviderScope &&
                (binding.IntentId != "" && x.IntentId == binding.IntentId || binding.ChargeId != "" && x.ChargeId == binding.ChargeId)).ToArray();
            // Every provider identity must have exactly one owner across the complete supplied binding manifest.
            if (bindings.Any(other => other.Transaction != binding.Transaction && other.ProviderScope == binding.ProviderScope &&
                (binding.IntentId != "" && other.IntentId == binding.IntentId || binding.ChargeId != "" && other.ChargeId == binding.ChargeId)) ||
                owned.Any(x => bindings.Any(other => other.Transaction != binding.Transaction && other.ProviderScope == x.ProviderScope &&
                    (x.IntentId != "" && other.IntentId == x.IntentId || x.ChargeId != "" && other.ChargeId == x.ChargeId))))
                throw new InvalidOperationException("Provider identity has conflicting owners.");
            if (owned.Length == 0) { unresolved++; Missing("provider_evidence_missing"); continue; }
            foreach (var entity in owned.Where(x=>x.Kind=="intent").GroupBy(x=>x.ObjectId)) {
                var latest=entity.Max(x=>x.OccurredAt);
                if(entity.Where(x=>x.OccurredAt==latest).Select(x=>x.Status).Distinct().Count()>1)
                    throw new InvalidOperationException("Ambiguous same-time intent states.");
            }
            var charges = owned.Where(x => x.Kind == "charge").GroupBy(x => x.ChargeId).Select(g => {
                var latest = g.Max(x => x.OccurredAt); var candidates = g.Where(x => x.OccurredAt == latest).ToArray();
                if (candidates.Select(x => (x.Status, x.Captured, x.Currency)).Distinct().Count() > 1)
                    throw new InvalidOperationException("Ambiguous same-time charge states.");
                return candidates.OrderBy(x => x.EventId, StringComparer.Ordinal).First();
            }).ToArray();
            var successes = charges.Where(x => x.Status == "succeeded" && x.Captured > 0).ToArray();
            if (successes.Length > 1) { multiple++; unresolved++; Missing("multiple_captured_attempts"); continue; }
            if (successes.Length == 0) {
                if (charges.Any(x => x.Status == "pending") || owned.Where(x => x.Kind == "intent").GroupBy(x=>x.IntentId).Select(g=>g.OrderByDescending(x=>x.OccurredAt).First()).Any(x => x.Status is "processing" or "requires_action" or "requires_confirmation")) pending++;
                else if (owned.Where(x=>x.Kind=="intent").GroupBy(x=>x.IntentId).Select(g=>g.OrderByDescending(x=>x.OccurredAt).First()).Any(x=>x.Status=="succeeded")) {
                    unresolved++; Missing("capture_not_verified");
                }
                else if (charges.Any(x => x.Status == "failed")) failed++;
                else { unresolved++; Missing("capture_not_verified"); }
                continue;
            }
            var success = successes[0];
            if (binding.Currency != "usd" || success.Currency != "usd" || success.Captured != checked(binding.Principal + binding.Tip + binding.Cover) ||
                binding.ChargeId != "" && binding.ChargeId != success.ChargeId || binding.IntentId != "" && binding.IntentId != success.IntentId) {
                unresolved++; Missing("currency_principal_or_identity_mismatch"); continue;
            }
            if (!used.Add((success.ProviderScope, success.ChargeId))) throw new InvalidOperationException("Capture counted twice.");
            donations++; principal = checked(principal + binding.Principal); tips = checked(tips + binding.Tip);
            cover = checked(cover + binding.Cover); captured = checked(captured + success.Captured!.Value);
            // Corrections belong to the original charge cohort even after session expiry/window end.
            var financial = observations.Where(x => x.ProviderScope == success.ProviderScope && x.ChargeId == success.ChargeId && x.Kind != "intent").ToArray();
            // Latest refund/dispute snapshot controls missing-evidence checks; all immutable balance identities are retained.
            foreach (var entity in financial.GroupBy(x => (x.Kind, x.ObjectId))) {
                var latest = entity.Max(x => x.OccurredAt);
                if (entity.Where(x => x.OccurredAt == latest).Any(x => !x.BalanceComplete)) { balancesComplete = false; Missing("balance_coverage_incomplete"); }
            }
            foreach (var balance in financial.SelectMany(x => x.Balances)) {
                if (balance.Currency != "usd") { balancesComplete = false; Missing("balance_currency_mismatch"); continue; }
                var key = (success.ProviderScope, balance.Id);
                if (ledger.TryGetValue(key, out var old) && old != balance) throw new InvalidOperationException("Conflicting balance transaction.");
                if (balanceOwners.TryGetValue(key,out var owner) && owner != success.ChargeId) throw new InvalidOperationException("Balance identity has conflicting charges.");
                balanceOwners[key] = success.ChargeId;
                ledger[key] = balance;
            }
            var captureBalances = financial.SelectMany(x => x.Balances).Where(x=>x.Kind=="capture").Distinct().ToArray();
            if (captureBalances.Length != 1 || captureBalances[0].Amount != success.Captured) {
                balancesComplete = false; Missing("capture_balance_missing");
            }
        }
        if (pending + failed + unresolved > 0) balancesComplete = false;
        var manifest = new { version = Version, window, observations = selected, bindings };
        string revision = Hash(Canonical(manifest));
        long Sum(Func<OutcomeBalance,long> selector) => ledger.Values.Aggregate(0L, (sum, item) => checked(sum + selector(item)));
        return JObject.FromObject(new {
            mode = "verified_outcome_projection", schema_version = 1, metric_version = Version, revision_sha256 = revision,
            runway = window.Runway, organization_id = window.Organization, resource_type = "campaign", resource_id = window.Campaign,
            window_start = window.Start, window_end_exclusive = window.End, as_of = window.AsOf,
            cohort_transactions = bindings.Count(x => x.CreatedAt >= window.Start && x.CreatedAt < window.End),
            verified_donations = donations, pending_transactions = pending, failed_transactions = failed, unresolved_transactions = unresolved,
            multiple_capture_transactions = multiple, currency = "usd", principal_minor = principal, tip_minor = tips, payer_cover_minor = cover,
            captured_minor = captured, observed_refund_debits_minor = -Sum(x => x.Kind == "refund" ? x.Amount : 0),
            observed_refund_reversals_minor = Sum(x => x.Kind == "refund_reversal" ? x.Amount : 0),
            observed_dispute_balance_change_minor = Sum(x => x.Kind == "dispute" ? x.Amount : 0),
            observed_processor_fee_minor = Sum(x => x.Fee), observed_balance_net_minor = Sum(x => x.Net),
            reconciled_balance_net_minor = balancesComplete && donations > 0 ? (long?)Sum(x => x.Net) : null,
            unassociated_event_count = observations.Count(x => !used.Contains((x.ProviderScope,x.ChargeId)) && !bindings.Any(b=>b.ProviderScope==x.ProviderScope && b.IntentId!="" && b.IntentId==x.IntentId)),
            observed_event_count = selected.Length, observed_balance_identity_count = ledger.Count, observed_balance_coverage_complete = balancesComplete && donations > 0,
            missing_evidence = reasons, coverage_watermark = new { event_time = selected.Select(x=>x.Observation.OccurredAt).DefaultIfEmpty(0).Max(), received_time = selected.Select(x=>x.ReceivedAt).DefaultIfEmpty(0).Max(), source_census_verified = false },
            financial_population_complete = false, exposure_population_complete = false, training_ready = false, optimization_enabled = false,
            limitations = new[] { "Signed observations verify provider origin, not complete delivery or settlement/payout.",
                "Balance net is the observed platform Stripe balance change, not organization net donation revenue. Refund allocation across principal/tip/cover is unknown.",
                "No conversion, uplift, abandonment, zero-donation labels or training eligibility is inferred from this incomplete cohort.",
                "Revision identifies the exact normalized evidence, binding manifest and as-of cutoff. A file hash alone does not authenticate imported evidence." }
        });
    }
}

public static class VerifiedOutcomeStore
{
    public static async Task AppendAsync(IAmazonDynamoDB db, OutcomeObservation observation, long receivedAt, CancellationToken ct)
    {
        VerifiedOutcome.Validate(observation);
        if (receivedAt <= 0) throw new ArgumentException("Invalid receipt timestamp.");
        await ImmutableAsync(db, observation.ProviderScope + "#verified-event#" + observation.EventId, "verified_outcome_event",
            observation.ProviderScope.Split('#')[0], VerifiedOutcome.Canonical(observation), receivedAt, ct);
    }
    public static async Task SaveRevisionAsync(IAmazonDynamoDB db, OutcomeWindow window, OutcomeEnvelope[] observations, OutcomeBinding[] bindings, CancellationToken ct)
    {
        var projection = VerifiedOutcome.Project(window, observations, bindings);
        string scope = DonationMeasurement.Scope(window.Runway, window.Organization, window.Campaign);
        await ImmutableAsync(db, scope + "#outcome-revision#" + projection.Value<string>("revision_sha256"), "verified_outcome_revision", window.Runway,
            VerifiedOutcome.Canonical(new { projection, window, observations = observations.Where(x=>x.ReceivedAt<=window.AsOf && x.Observation.OccurredAt<=window.AsOf).GroupBy(x=>(x.Observation.ProviderScope,x.Observation.EventId)).Select(g=>g.OrderBy(x=>x.ReceivedAt).First()).OrderBy(x=>x.Observation.ProviderScope,StringComparer.Ordinal).ThenBy(x=>x.Observation.EventId,StringComparer.Ordinal), bindings = bindings.Distinct().OrderBy(x=>x.Transaction,StringComparer.Ordinal) }), window.AsOf, ct, window.Organization, window.Campaign);
    }
    private static async Task ImmutableAsync(IAmazonDynamoDB db, string key, string kind, string runway, string payload, long created, CancellationToken ct, string organization = "", string campaign = "")
    {
        if (Encoding.UTF8.GetByteCount(payload) > 300000) throw new InvalidOperationException("Immutable evidence exceeds item budget.");
        var row = DonationMeasurement.Key(key);
        row["Kind"] = new(kind); row["Runway"] = new(runway); row["SchemaVersion"] = new(){N="1"};
        if (organization != "") { row["OrganizationID"] = new(organization); row["CampaignID"] = new(campaign); }
        row["Payload"] = new(payload); row["CreatedAt"] = new(){N=created.ToString(System.Globalization.CultureInfo.InvariantCulture)};
        // No session TTL: late financial corrections must not disappear with browser assignments.
        try { await db.PutItemAsync(new PutItemRequest{TableName=DonationMeasurement.Table,Item=row,ConditionExpression="attribute_not_exists(pk)"},ct); }
        catch(ConditionalCheckFailedException) {
            var old=(await db.GetItemAsync(new GetItemRequest{TableName=DonationMeasurement.Table,Key=DonationMeasurement.Key(key),ConsistentRead=true},ct)).Item;
            if(old == null || !old.TryGetValue("Payload",out var saved) || saved.S != payload || !old.TryGetValue("Kind",out var savedKind) || savedKind.S != kind)
                throw new InvalidOperationException("Immutable financial evidence conflict.");
        }
    }
}
