using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model;

public sealed class BaselineMeasurementEvent
{
    [JsonProperty("event_id")] public string EventId { get; set; } = "";
    [JsonProperty("page_id")] public string PageId { get; set; } = "";
    [JsonProperty("sequence")] public int Sequence { get; set; }
    [JsonProperty("kind")] public string Kind { get; set; } = "";
    [JsonProperty("attempt_id")] public string? AttemptId { get; set; }
    [JsonProperty("amount_minor")] public long? AmountMinor { get; set; }
    [JsonProperty("currency")] public string? Currency { get; set; }
    [JsonProperty("frequency")] public string? Frequency { get; set; }
    [JsonProperty("checkout_step")] public int? CheckoutStep { get; set; }
    [JsonProperty("fee_cover_offered")] public bool? FeeCoverOffered { get; set; }
    [JsonProperty("fee_cover_selected")] public bool? FeeCoverSelected { get; set; }
    [JsonProperty("fee_cover_minor")] public long? FeeCoverMinor { get; set; }
}

public sealed record BaselineMeasurementReceipt(
    [property: JsonProperty("assignment_id")] string AssignmentId,
    [property: JsonProperty("receipt")] string Receipt,
    [property: JsonProperty("expires_at")] long ExpiresAt,
    [property: JsonProperty("settings_fingerprint")] string SettingsFingerprint);

// Client observations are unverified behavior; payment outcomes remain provider-verified. No private answers or model authority.
public static class BaselineMeasurement
{
    public static readonly string[] EventKinds = { "baseline_exposed", "preset_selected", "custom_amount_committed", "checkout_started", "frequency_changed", "checkout_progress", "fee_coverage_changed" };
    public static bool Enabled(string runway, string organization, string campaign, DonationRuntimeSettings? runtime = null) =>
        runtime?.BaselineEnabled == true && DonationMeasurement.Enabled(runway, organization, campaign, runtime);
    private static string Text(Dictionary<string, AttributeValue> row, string key) => row.TryGetValue(key, out var value) ? value.S ?? value.N ?? (value.BOOL.HasValue ? value.BOOL.Value.ToString() : "") : "";
    private static AttributeValue Number(long value) => new() { N = value.ToString(CultureInfo.InvariantCulture) };
    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
    private static string Fingerprint(IntakeSettingsDb settings) => Hash(JsonConvert.SerializeObject(new { settings.PredefinedAmounts, settings.AllowCustomDonation,
            settings.MinimumDonationAmount, settings.DefaultFrequency, settings.RecurringFrequencies, settings.AdditionalInformation }));
    private static bool Hex(string value) => value?.Length == 64 && value.All(character => character is >= '0' and <= '9' or >= 'a' and <= 'f');

    private static async Task<IntakeSettingsDb?> ReadConsentAsync(IAmazonDynamoDB db, string runway, string campaign, CancellationToken ct, DonationRuntimeSettings runtime)
    {
        var response = await db.GetItemAsync(new GetItemRequest { TableName = "IntakeSettings",
            Key = new() { ["IntakeSettingsID"] = new(campaign) }, ConsistentRead = true }, ct);
        if (response.Item == null || response.Item.Count == 0) return null;
        var settings = DbCRUD<IntakeSettingsDb>.FromStorageAttributes(response.Item);
        return DonationMeasurement.Consent(settings, runway, runtime) && settings.AllowCurrencies?.Count == 1 && settings.AllowCurrencies[0] == "USD" ? settings : null;
    }

    public static async Task<BaselineMeasurementReceipt?> RegisterAsync(IAmazonDynamoDB db, string runway,
        string organization, string campaign, string session, DateTimeOffset now, CancellationToken ct, DonationSessionContext? context = null)
    {
        var runtime = await DonationRuntimeSettings.ReadAsync(db, runway, ct);
        if (!Enabled(runway, organization, campaign, runtime) || context != null && !context.Valid()) return null;
        session = DonationMeasurement.Session(session);
        var settings = await ReadConsentAsync(db, runway, campaign, ct, runtime);
        if (settings == null || !await DonationMeasurement.RegisterAsync(db, runway, organization, campaign, session, now, ct, context)) return null;
        string scope = DonationMeasurement.Scope(runway, organization, campaign);
        string assignment = Hash("baseline-v2#" + scope + "#" + session);
        string key = scope + "#baseline#" + session;
        var sessionRow = (await db.GetItemAsync(new GetItemRequest { TableName = DonationMeasurement.Table,
            Key = DonationMeasurement.Key(scope + "#session#" + session), ConsistentRead = true }, ct)).Item;
        if (sessionRow == null || !long.TryParse(Text(sessionRow, "SessionExpiresAt"), out var expires) || expires <= now.ToUnixTimeSeconds()) return null;
        string fingerprint = Fingerprint(settings);
        var row = DonationMeasurement.Key(key);
        row["Kind"] = new("baseline_assignment"); row["SchemaVersion"] = Number(2);
        row["Runway"] = new(runway); row["OrganizationID"] = new(organization); row["CampaignID"] = new(campaign);
        row["SessionID"] = new(session); row["AssignmentID"] = new(assignment);
        if (context != null) row["SessionContext"] = new(VerifiedOutcome.Canonical(context));
        row["Receipt"] = new(Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant());
        row["SettingsFingerprint"] = new(fingerprint); row["AssignmentExpiresAt"] = Number(expires);
        row["CreatedAt"] = Number(now.ToUnixTimeSeconds()); row["expires_at"] = Number(now.AddDays(90).ToUnixTimeSeconds());
        try { await db.PutItemAsync(new PutItemRequest { TableName = DonationMeasurement.Table, Item = row, ConditionExpression = "attribute_not_exists(pk)" }, ct); }
        catch (ConditionalCheckFailedException)
        {
            row = (await db.GetItemAsync(new GetItemRequest { TableName = DonationMeasurement.Table,
                Key = DonationMeasurement.Key(key), ConsistentRead = true }, ct)).Item;
        }
        if (!Matches(row, scope, session, assignment, now) || Text(row, "SettingsFingerprint") != fingerprint) return null;
        return new(assignment, Text(row, "Receipt"), long.Parse(Text(row, "AssignmentExpiresAt"), CultureInfo.InvariantCulture), fingerprint);
    }

    private static bool Matches(Dictionary<string, AttributeValue>? row, string scope, string session, string assignment, DateTimeOffset now)
    {
        if (row == null) return false;
        var parts = scope.Split('#');
        return Text(row, "pk") == scope + "#baseline#" + session && Text(row, "Kind") == "baseline_assignment" && Text(row, "SchemaVersion") == "2" &&
            Text(row, "Runway") == parts[0] && Text(row, "OrganizationID") == parts[1] && Text(row, "CampaignID") == parts[2] &&
            Text(row, "SessionID") == session && Text(row, "AssignmentID") == assignment && Hex(Text(row, "Receipt")) &&
            long.TryParse(Text(row, "AssignmentExpiresAt"), out var expiry) && expiry > now.ToUnixTimeSeconds();
    }

    public static async Task<bool> RecordAsync(IAmazonDynamoDB db, string runway, string organization, string campaign,
        string session, string assignment, string receipt, IReadOnlyList<BaselineMeasurementEvent> events, DateTimeOffset now, CancellationToken ct)
    {
        var runtime = await DonationRuntimeSettings.ReadAsync(db, runway, ct);
        if (!Enabled(runway, organization, campaign, runtime) || !Hex(assignment) || !Hex(receipt) || events == null || events.Count is < 1 or > 10) return false;
        session = DonationMeasurement.Session(session);
        // Validate the entire batch before any event write. Partial DB failures are retryable with identical IDs.
        if (events.Any(item => item == null || !Guid.TryParseExact(item.EventId, "D", out var eventId) || eventId == Guid.Empty || eventId.ToString("D") != item.EventId ||
            !Guid.TryParseExact(item.PageId, "D", out var pageId) || pageId == Guid.Empty || pageId.ToString("D") != item.PageId || item.Sequence is < 1 or > 128 || !EventKinds.Contains(item.Kind) ||
            item.FeeCoverMinor is < 0 or > 100000000 || item.AmountMinor is <= 0 or > 100000000 || (item.AmountMinor.HasValue ? item.Currency != "usd" : item.Currency != null) ||
            (item.Frequency != null && !new[]{"onetime","weekly","biweekly","monthly","quarterly","annually","yearly"}.Contains(item.Frequency)) ||
            (item.CheckoutStep != null && (item.Kind != "checkout_progress" || item.CheckoutStep is < 0 or > 10)) ||
            (item.Kind == "checkout_started" ? !Guid.TryParseExact(item.AttemptId, "D", out var attempt) || attempt == Guid.Empty || attempt.ToString("D") != item.AttemptId : item.AttemptId != null))) return false;
        if (events.Select(item => (item.PageId, item.Sequence)).Distinct().Count() != events.Count || events.Select(item => item.EventId).Distinct().Count() != events.Count) return false;
        var settings = await ReadConsentAsync(db, runway, campaign, ct, runtime);
        if (settings == null) return false;
        string scope = DonationMeasurement.Scope(runway, organization, campaign);
        var owner = (await db.GetItemAsync(new GetItemRequest { TableName = DonationMeasurement.Table,
            Key = DonationMeasurement.Key(scope + "#baseline#" + session), ConsistentRead = true }, ct)).Item;
        if (!Matches(owner, scope, session, assignment, now) || Text(owner, "SettingsFingerprint") != Fingerprint(settings) || !CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(receipt), Encoding.ASCII.GetBytes(Text(owner, "Receipt")))) return false;
        foreach (var item in events)
        {
            var row = DonationMeasurement.Key(scope + "#event#" + assignment + "#" + item.EventId);
            row["Kind"] = new("baseline_event"); row["SchemaVersion"] = Number(2);
            row["Runway"] = new(runway); row["OrganizationID"] = new(organization); row["CampaignID"] = new(campaign);
            row["SessionID"] = new(session); row["AssignmentID"] = new(assignment);
            row["EventID"] = new(item.EventId); row["PageID"] = new(item.PageId); row["Sequence"] = Number(item.Sequence);
            if (item.AmountMinor.HasValue) { row["AmountMinor"] = Number(item.AmountMinor.Value); row["Currency"] = new("usd"); }
            if (item.Frequency != null) row["Frequency"] = new(item.Frequency);
            if (item.CheckoutStep.HasValue) row["CheckoutStep"] = Number(item.CheckoutStep.Value);
            if (item.FeeCoverOffered.HasValue) row["FeeCoverOffered"] = new(){ BOOL = item.FeeCoverOffered.Value };
            if (item.FeeCoverSelected.HasValue) row["FeeCoverSelected"] = new(){ BOOL = item.FeeCoverSelected.Value };
            if (item.FeeCoverMinor.HasValue) row["FeeCoverMinor"] = Number(item.FeeCoverMinor.Value);
            row["EventKind"] = new(item.Kind); row["AttemptID"] = new(item.AttemptId ?? "");
            row["CreatedAt"] = Number(now.ToUnixTimeSeconds()); row["expires_at"] = Number(now.AddDays(90).ToUnixTimeSeconds());
            var sequence = new Dictionary<string, AttributeValue>(row)
            {
                ["pk"] = new(scope + "#sequence#" + assignment + "#" + item.PageId + "#" + item.Sequence),
                ["Kind"] = new("baseline_sequence")
            };
            try
            {
                await db.TransactWriteItemsAsync(new TransactWriteItemsRequest { TransactItems = new()
                {
                    new() { Put = new Put { TableName = DonationMeasurement.Table, Item = row, ConditionExpression = "attribute_not_exists(pk)" } },
                    new() { Put = new Put { TableName = DonationMeasurement.Table, Item = sequence, ConditionExpression = "attribute_not_exists(pk)" } }
                } }, ct);
            }
            catch (TransactionCanceledException)
            {
                var saved = (await db.GetItemAsync(new GetItemRequest { TableName = DonationMeasurement.Table, Key = DonationMeasurement.Key(row["pk"].S), ConsistentRead = true }, ct)).Item;
                var savedSequence = (await db.GetItemAsync(new GetItemRequest { TableName = DonationMeasurement.Table, Key = DonationMeasurement.Key(sequence["pk"].S), ConsistentRead = true }, ct)).Item;
                if (saved == null || savedSequence == null || row.Keys.Union(new[]{"AmountMinor","Currency","Frequency","CheckoutStep","FeeCoverOffered","FeeCoverSelected","FeeCoverMinor"}).Where(key => key is not ("CreatedAt" or "expires_at")).Any(key => Text(saved, key) != Text(row, key)) ||
                    sequence.Keys.Union(new[]{"AmountMinor","Currency","Frequency","CheckoutStep","FeeCoverOffered","FeeCoverSelected","FeeCoverMinor"}).Where(key => key is not ("CreatedAt" or "expires_at")).Any(key => Text(savedSequence, key) != Text(sequence, key))) return false;
            }
        }
        return true;
    }
}
