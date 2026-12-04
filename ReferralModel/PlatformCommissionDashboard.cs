using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Referral.Model
{
    public sealed class PlatformCommissionPage
    {
        [JsonProperty("commissions")] public List<PlatformCommissionRow> Commissions { get; set; } = new();
        [JsonProperty("policies")] public List<PlatformCommissionPolicy> Policies { get; set; } = new();
        [JsonProperty("next_cursor")] public string NextCursor { get; set; } = "";
        [JsonProperty("as_of")] public DateTime AsOf { get; set; }
        [JsonProperty("time_zone")] public string TimeZone { get; set; } = "";
        [JsonProperty("lookback_days")] public int LookbackDays { get; set; } = 180;
    }

    public sealed class PlatformCommissionRow
    {
        [JsonProperty("id")] public string ID { get; set; } = "";
        [JsonProperty("referrer_id")] public string ReferrerID { get; set; } = "";
        [JsonProperty("referrer")] public string Referrer { get; set; } = "";
        [JsonProperty("organization_id")] public string OrganizationID { get; set; } = "";
        [JsonProperty("organization")] public string Organization { get; set; } = "";
        [JsonProperty("referrer_type")] public string ReferrerType { get; set; } = "";
        [JsonProperty("program_id")] public string ProgramID { get; set; } = "";
        [JsonProperty("program")] public string Program { get; set; } = "";
        [JsonProperty("source")] public string Source { get; set; } = "";
        [JsonProperty("gross_revenue")] public decimal GrossRevenue { get; set; }
        [JsonProperty("rate")] public decimal Rate { get; set; }
        [JsonProperty("commission")] public decimal Commission { get; set; }
        [JsonProperty("currency")] public string Currency { get; set; } = "";
        [JsonProperty("status")] public string Status { get; set; } = "";
        [JsonProperty("earned_at")] public DateTime EarnedAt { get; set; }
        [JsonProperty("release_at")] public DateTime? ReleaseAt { get; set; }
        [JsonProperty("paid_at")] public DateTime? PaidAt { get; set; }
        [JsonProperty("verification_hold")] public bool VerificationHold { get; set; }
        [JsonProperty("payout_failed")] public bool PayoutFailed { get; set; }
        [JsonProperty("nearing_release")] public bool NearingRelease { get; set; }
        [JsonProperty("redemption_id")] public string RedemptionID { get; set; } = "";
        [JsonProperty("eligibility_reason")] public string EligibilityReason { get; set; } = "";
    }

    public sealed class PlatformCommissionPolicy
    {
        [JsonProperty("id")] public string ID { get; set; } = "";
        [JsonProperty("name")] public string Name { get; set; } = "";
        [JsonProperty("program_id")] public string ProgramID { get; set; } = "";
        [JsonProperty("description")] public string Description { get; set; } = "";
        [JsonProperty("hold_days")] public int HoldDays { get; set; }
        [JsonProperty("require_verified_nonprofit")] public bool? RequireVerifiedNonprofit { get; set; }
    }

    /// <summary>Read-only platform reporting. Does not invoke the legacy commission reader, which repairs records on read.</summary>
    public static class PlatformCommissionDashboard
    {
        public const int PageSize = 250;
        private sealed class Cursor
        {
            public string CommissionID { get; set; } = "";
            public DateTime AsOf { get; set; }
        }

        public static bool CanRead(OperationsAccess access, AccountDb organization, string runway) =>
            access?.Allowed == true && (access.IsPlatformOperator ||
                (organization != null && organization.AccountID == access.OrganizationID &&
                 organization.Runway == runway && organization.AccountType == "organization" && organization.IsPlatformAccount));

        public static (string CommissionID, DateTime AsOf) ReadCursor(string value, DateTime now)
        {
            if (string.IsNullOrEmpty(value)) return ("", now);
            try
            {
                if (value.Length > 2048) throw new FormatException();
                var cursor = JsonConvert.DeserializeObject<Cursor>(Encoding.UTF8.GetString(Convert.FromBase64String(value)));
                if (cursor == null || string.IsNullOrWhiteSpace(cursor.CommissionID) || cursor.CommissionID.Length > 256 ||
                    cursor.AsOf.Kind != DateTimeKind.Utc || cursor.AsOf > now || cursor.AsOf < now.AddHours(-1))
                    throw new FormatException();
                return (cursor.CommissionID, cursor.AsOf);
            }
            catch (Exception ex) when (ex is FormatException || ex is JsonException || ex is ArgumentException)
            {
                throw ResponseStatusFactory.BadRequest("Invalid or expired commission cursor. Refresh the dashboard.");
            }
        }

        public static string WriteCursor(string commissionID, DateTime asOf) =>
            Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new Cursor { CommissionID = commissionID, AsOf = asOf })));

        public static PlatformCommissionRow Map(ReferralCommissionDb row, JObject account, JObject profile, JObject redemption, DateTime asOf)
        {
            string type = (string)account?["AccountType"] ?? "";
            string name = type == "organization" ? (string)profile?["DisplayName"] :
                string.Join(" ", new[] { (string)profile?["Firstname"], (string)profile?["Lastname"] }.Where(x => !string.IsNullOrWhiteSpace(x)));
            if (string.IsNullOrWhiteSpace(name)) name = (string)profile?["Name"];
            string status = (row.Status ?? "").ToLowerInvariant();
            bool unsettled = status != "paid" && status != "reversed" && status != "cancelled";
            return new PlatformCommissionRow
            {
                ID = row.CommissionID,
                ReferrerID = row.ReferrerAccountID,
                Referrer = string.IsNullOrWhiteSpace(name) ? row.ReferrerAccountID : name,
                ReferrerType = type == "organization" ? "Organization" : type == "individual" || type == "user" ? "Individual" : "Unknown",
                OrganizationID = row.RefereeAccountID,
                Organization = string.IsNullOrWhiteSpace(row.RefereeAccountName) ? row.RefereeAccountID : row.RefereeAccountName,
                ProgramID = row.ProgramID,
                Program = string.IsNullOrWhiteSpace(row.ProgramName) ? row.ProgramID : row.ProgramName,
                Source = row.CommissionType == "subscription" || row.SourceTransactionType == "subscription" ? "Subscription" :
                    row.CommissionType == "platform-fee" ? "Platform Fee" : row.SourceTransactionType,
                GrossRevenue = row.GrossAmount,
                Rate = row.CommissionRate,
                Commission = row.CommissionAmount,
                Currency = string.IsNullOrWhiteSpace(row.Currency) ? "UNKNOWN" : row.Currency.ToUpperInvariant(),
                Status = status,
                EarnedAt = DateTime.SpecifyKind(row.EarnedDate, DateTimeKind.Utc),
                ReleaseAt = row.AvailableDate.HasValue ? DateTime.SpecifyKind(row.AvailableDate.Value, DateTimeKind.Utc) : null,
                PaidAt = row.PaidDate.HasValue ? DateTime.SpecifyKind(row.PaidDate.Value, DateTimeKind.Utc) : null,
                VerificationHold = unsettled && row.EligibilityStatus == "blocked" &&
                    (row.EligibilityReason ?? "").Contains("verified", StringComparison.OrdinalIgnoreCase),
                PayoutFailed = unsettled && (string)redemption?["Status"] == ReferralRedemptionStatus.Failed,
                NearingRelease = status == "pending" && row.AvailableDate > asOf && row.AvailableDate <= asOf.AddDays(7),
                RedemptionID = row.RedemptionID,
                EligibilityReason = row.EligibilityReason,
            };
        }

        public static async Task<PlatformCommissionPage> ReadPageAsync(IAmazonDynamoDB db, string runway, string timeZone, string cursor, DateTime now, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(runway)) throw ResponseStatusFactory.Forbidden("An environment is required.");
            var position = ReadCursor(cursor, now);
            var scan = await db.ScanAsync(new ScanRequest
            {
                TableName = "ReferralCommission",
                Limit = PageSize,
                FilterExpression = "#runway = :runway",
                ExpressionAttributeNames = new() { ["#runway"] = "Runway" },
                ExpressionAttributeValues = new() { [":runway"] = new AttributeValue(runway) },
                ExclusiveStartKey = string.IsNullOrEmpty(position.CommissionID) ? null : new() { ["CommissionID"] = new AttributeValue(position.CommissionID) },
            }, cancellationToken);
            // Filter typed dates after conversion: historical Dynamo date encodings are not safely lexically comparable.
            var rows = scan.Items.Select(item => JObject.Parse(Document.FromAttributeMap(item).ToJson()))
                .Where(record => (string)record["Runway"] == runway)
                .Select(record => ReadCommission(record))
                .Where(row => row != null && row.Runway == runway && row.EarnedDate > position.AsOf.AddDays(-180) && row.EarnedDate <= position.AsOf).ToList();
            var accounts = await ReadItemsAsync(db, "Account", "AccountID", rows.Select(row => row.ReferrerAccountID), "AccountID, AccountType, Runway", runway, cancellationToken);
            var organizations = await ReadItemsAsync(db, "Organization", "AccountID", accounts.Where(pair => (string)pair.Value["AccountType"] == "organization").Select(pair => pair.Key), "AccountID, DisplayName, #name, Runway", runway, cancellationToken);
            var individuals = await ReadItemsAsync(db, "Individual", "AccountID", accounts.Where(pair => (string)pair.Value["AccountType"] != "organization").Select(pair => pair.Key), "AccountID, Firstname, Lastname, Runway", runway, cancellationToken);
            var redemptions = await ReadItemsAsync(db, "ReferralRedemption", "RedemptionID", rows.Select(row => row.RedemptionID), "RedemptionID, #status, ReferrerAccountID, Runway", runway, cancellationToken);
            var policies = await ReadItemsAsync(db, "ReferralPayoutPolicy", "PolicyID", rows.Select(row => row.PayoutPolicyID), "PolicyID, PolicyName, ProgramID, Description, HoldDays, RequireVerifiedNonprofit, Runway", runway, cancellationToken);
            var result = new PlatformCommissionPage { AsOf = position.AsOf, TimeZone = timeZone ?? "" };
            foreach (var row in rows)
            {
                accounts.TryGetValue(row.ReferrerAccountID, out var account);
                var profiles = (string)account?["AccountType"] == "organization" ? organizations : individuals;
                profiles.TryGetValue(row.ReferrerAccountID, out var profile);
                redemptions.TryGetValue(row.RedemptionID ?? "", out var redemption);
                if ((string)redemption?["ReferrerAccountID"] != row.ReferrerAccountID) redemption = null;
                result.Commissions.Add(Map(row, account, profile, redemption, position.AsOf));
            }
            result.Policies = policies.Values.Select(policy => new PlatformCommissionPolicy
            {
                ID = (string)policy["PolicyID"], Name = (string)policy["PolicyName"], ProgramID = (string)policy["ProgramID"],
                Description = (string)policy["Description"], HoldDays = (int?)policy["HoldDays"] ?? 0,
                RequireVerifiedNonprofit = (bool?)policy["RequireVerifiedNonprofit"],
            }).ToList();
            if (scan.LastEvaluatedKey?.TryGetValue("CommissionID", out var last) == true)
                result.NextCursor = WriteCursor(last.S, position.AsOf);
            return result;
        }

        private static ReferralCommissionDb ReadCommission(JObject record)
        {
            // Missing fields must not inherit the persistence model's monetary/date defaults.
            foreach (string field in new[] { "CommissionID", "ReferrerAccountID", "RefereeAccountID", "EarnedDate", "CommissionAmount", "GrossAmount" })
                if (record[field] == null || record[field].Type == JTokenType.Null || string.IsNullOrWhiteSpace(record[field].ToString()))
                    throw ResponseStatusFactory.Failed("A commission record is incomplete. Please contact platform support.");
            return record.ToObject<ReferralCommissionDb>();
        }

        private static async Task<Dictionary<string, JObject>> ReadItemsAsync(IAmazonDynamoDB db, string table, string key, IEnumerable<string> ids, string projection, string runway, CancellationToken cancellationToken)
        {
            var result = new Dictionary<string, JObject>();
            foreach (var chunk in ids.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().Chunk(100))
            {
                var names = new Dictionary<string, string>();
                if (projection.Contains("#name")) names["#name"] = "Name";
                if (projection.Contains("#status")) names["#status"] = "Status";
                var pending = new Dictionary<string, KeysAndAttributes> { [table] = new()
                {
                    Keys = chunk.Select(id => new Dictionary<string, AttributeValue> { [key] = new(id) }).ToList(),
                    ProjectionExpression = projection,
                    ExpressionAttributeNames = names.Count > 0 ? names : null,
                } };
                for (int attempt = 0; pending.Count > 0; attempt++)
                {
                    if (attempt >= 5) throw ResponseStatusFactory.Failed("Commission details are temporarily unavailable. Retry the dashboard.");
                    if (attempt > 0) await Task.Delay(50 * (1 << attempt), cancellationToken);
                    var response = await db.BatchGetItemAsync(new BatchGetItemRequest { RequestItems = pending }, cancellationToken);
                    if (response.Responses.TryGetValue(table, out var items))
                        foreach (var item in items)
                        {
                            var record = JObject.Parse(Document.FromAttributeMap(item).ToJson());
                            if ((string)record["Runway"] == runway) result[(string)record[key]] = record;
                        }
                    pending = response.UnprocessedKeys ?? new();
                }
            }
            return result;
        }
    }
}
