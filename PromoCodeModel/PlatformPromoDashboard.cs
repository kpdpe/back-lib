using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.DynamoDBv2.DocumentModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.DataModel.Model;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.PromoCode.Model
{
    public sealed class PromoDashboardPage
    {
        public List<object> promo_codes { get; set; } = new();
        public List<object> transactions { get; set; } = new();
        public List<PromoCodeBenefit> benefits { get; set; } = new();
        public string next_cursor { get; set; } = "";
        public DateTime as_of { get; set; }
        public string time_zone { get; set; } = "";
        public int lookback_days { get; set; } = 0;
    }

    // Reads the canonical payee journal, never transactionreport's donation totals.
    public static class PlatformPromoDashboard
    {
        private sealed class Cursor
        {
            public string Phase { get; set; } = "Journal";
            public string Key { get; set; } = "";
            public string SortKey { get; set; } = "";
            public string Runway { get; set; } = "";
            public DateTime AsOf { get; set; }
        }

        private static readonly string[] UsageTables = { "PlatformPayment", "PaymentTransaction", "StoreFrontOrder", "TicketOrder", "SignupOrder", "RaffleTicketOrder" };
        private const string PlatformOwner = "00000000-0000-0000-0000-000000000000";
        private static bool SameRunway(string value, string runway) => value == runway || (runway == "dev" && value == "development");

        public static IEnumerable<object> MapUsage(JObject record, string table, string runway, DateTime asOf, ISet<string> platformCodes)
        {
            if (!SameRunway((string)record["Runway"], runway)) yield break;
            bool platformPayment = table == "PlatformPayment";
            bool payment = table == "PaymentTransaction";
            if (platformPayment && (string)record["PayeeAccountID"] != PlatformOwner) yield break;
            if (payment && ((string)record["PayerAccountID"] != PlatformOwner || (string)record["TransactionType"] != "promo_discount")) yield break;
            string transaction = (string)record["TransactionID"];
            string organization = (string)record[platformPayment || (!payment && (string)record["PayeeAccountID"] == PlatformOwner) ? "PayerAccountID" : "PayeeAccountID"];
            var date = record["CreateDate"]?.ToObject<DateTime?>();
            if (string.IsNullOrWhiteSpace(transaction) || string.IsNullOrWhiteSpace(organization) || !date.HasValue || date > asOf) yield break;
            JObject paymentSnapshot = null;
            if (platformPayment && record["PaymentRecord"]?.Type == JTokenType.String) {
                try { var envelope = JObject.Parse((string)record["PaymentRecord"]); paymentSnapshot = (envelope["payment_record"] ?? envelope["PaymentRecord"]) as JObject; } catch (JsonException) { }
            }
            JToken applied = platformPayment ? paymentSnapshot?["applied_promo_codes"] ?? paymentSnapshot?["AppliedPromoCodes"] : payment ? record["ReferenceID"] : record["AppliedPromoCodes"];
            if (applied?.Type == JTokenType.String) {
                try { applied = JToken.Parse((string)applied); } catch (JsonException) { applied = null; }
            }
            if (applied is not JArray entries) yield break;
            var seen = new HashSet<string>();
            foreach (var promo in entries.OfType<JObject>()) {
                string id = (string)(promo["promo_code_id"] ?? promo["PromoCodeID"]);
                if (string.IsNullOrEmpty(id) || !platformCodes.Contains(id) || !seen.Add(id)) continue;
                decimal? discount = (promo["discount_amount"] ?? promo["DiscountAmount"])?.ToObject<decimal?>();
                if (discount < 0) discount = null;
                yield return new {
                    id = transaction, organization_id = organization, organization,
                    date = DateTime.SpecifyKind(date.Value, DateTimeKind.Utc), channel = payment ? "Promo discount" : table.Replace("Order", ""),
                    status = (string)record["StatusState"] ?? "unknown", currency = "UNKNOWN",
                    original_fee = (decimal?)null, discount_amount = (decimal?)null, final_fee = (decimal?)null,
                    usage_discount_amount = discount,
                    payment_amount = platformPayment ? (paymentSnapshot?["amount"] ?? paymentSnapshot?["Amount"])?.ToObject<decimal?>() : payment ? (decimal?)null : record["TotalAmount"]?.ToObject<decimal?>(),
                    record_kind = table, evidence = discount.HasValue ? "Recorded usage discount; platform fee unavailable" : "Discount unavailable",
                    promo_id = id, promo_code = (string)(promo["promo_code"] ?? promo["PromoCode"]) ?? id,
                    benefit_start = (DateTime?)null, benefit_end = (DateTime?)null
                };
            }
        }

        private static async Task<PromoDashboardPage> ReadUsagePageAsync(IAmazonDynamoDB db, Cursor position, string timeZone, ISet<string> codes, CancellationToken token)
        {
            bool payment = position.Phase == "PaymentTransaction";
            bool platformPayment = position.Phase == "PlatformPayment";
            string keyName = payment || platformPayment ? "TransactionID" : position.Phase == "RaffleTicketOrder" ? "TicketOrderID" : position.Phase + "ID";
            var key = string.IsNullOrEmpty(position.Key) ? null : new Dictionary<string, AttributeValue> { [keyName] = new AttributeValue(position.Key) };
            List<Dictionary<string, AttributeValue>> items;
            Dictionary<string, AttributeValue> lastKey;
            var values = new Dictionary<string, AttributeValue> {
                [":runway"] = new AttributeValue(position.Runway),
                [":legacy"] = new AttributeValue(position.Runway == "dev" ? "development" : position.Runway)
            };
            string filter = "(Runway = :runway OR Runway = :legacy)";
            if (payment) {
                if (key != null) key["PayerAccountID"] = new AttributeValue(PlatformOwner);
                values[":owner"] = new AttributeValue(PlatformOwner);
                values[":type"] = new AttributeValue("promo_discount");
                var page = await db.QueryAsync(new QueryRequest {
                    TableName = position.Phase, IndexName = "PayerAccountID-index", Limit = 100,
                    KeyConditionExpression = "PayerAccountID = :owner", FilterExpression = filter + " AND TransactionType = :type",
                    ExpressionAttributeValues = values, ExclusiveStartKey = key,
                    ProjectionExpression = "TransactionID, PayerAccountID, PayeeAccountID, TransactionType, CreateDate, StatusState, Runway, ReferenceID"
                }, token);
                items = page.Items; lastKey = page.LastEvaluatedKey;
            } else {
                // Order discount evaluation selects codes belonging to the selling account.
                // Platform subscriptions likewise persist under the platform payee index.
                if (key != null) key["PayeeAccountID"] = new AttributeValue(PlatformOwner);
                values[":owner"] = new AttributeValue(PlatformOwner);
                var page = await db.QueryAsync(new QueryRequest {
                    TableName = platformPayment ? "PaymentTransaction" : position.Phase, IndexName = "PayeeAccountID-index",
                    Limit = 50, ExclusiveStartKey = key, KeyConditionExpression = "PayeeAccountID = :owner",
                    FilterExpression = filter, ExpressionAttributeValues = values,
                    ProjectionExpression = platformPayment ? "TransactionID, PayerAccountID, PayeeAccountID, CreateDate, StatusState, Runway, PaymentRecord" : keyName + ", TransactionID, PayerAccountID, PayeeAccountID, CreateDate, StatusState, Runway, AppliedPromoCodes, TotalAmount"
                }, token);
                items = page.Items; lastKey = page.LastEvaluatedKey;
            }
            var result = new PromoDashboardPage { as_of = position.AsOf, time_zone = timeZone ?? "" };
            foreach (var item in items) result.transactions.AddRange(MapUsage(JObject.Parse(Document.FromAttributeMap(item).ToJson()), position.Phase, position.Runway, position.AsOf, codes));
            if (lastKey?.Count > 0) position.Key = lastKey[keyName].S;
            else {
                int next = Array.IndexOf(UsageTables, position.Phase) + 1;
                if (next == UsageTables.Length) return result;
                position.Phase = UsageTables[next]; position.Key = "";
            }
            result.next_cursor = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(position)));
            return result;
        }

        public static bool CanRead(OperationsAccess access, AccountDb organization, string runway) =>
            access?.Allowed == true && (access.IsPlatformOperator ||
                (organization != null && organization.AccountID == access.OrganizationID &&
                 organization.Runway == runway && organization.AccountType == "organization" && organization.IsPlatformAccount));

        public static object Map(JObject record, string runway, DateTime asOf)
        {
            // Payer and fee entries must never duplicate the payee's discount.
            if (!SameRunway((string)record["Runway"], runway) || (string)record["EntryType"] != "credit" ||
                (string)record["Transaction"] != "payment" || (string)record["AccountType"] != "organization" ||
                string.IsNullOrWhiteSpace((string)record["TransactionID"]) ||
                (string)record["JournalID"] != (string)record["TransactionID"]) return null;
            var date = record["CreateDate"]?.ToObject<DateTime?>();
            if (!date.HasValue || date > asOf) return null;
            var feeToken = record["ApplicationFee"];
            var fee = feeToken?.Type == JTokenType.String ? JObject.Parse((string)feeToken) : feeToken as JObject;
            JToken Value(string snake, string pascal) => fee?[snake] ?? fee?[pascal];
            var benefit = Value("platform_fee_promo_benefit", "PlatformFeePromoBenefit")?.ToObject<PromoCodeBenefit>();
            decimal? finalFee = Value("platform_fee", "PlatformFee")?.ToObject<decimal?>();
            decimal? discount = Value("platform_fee_promo_discount_amount", "PlatformFeePromoDiscountAmount")?.ToObject<decimal?>();
            decimal? original = Value("original_platform_fee", "OriginalPlatformFee")?.ToObject<decimal?>();
            string evidence = "recorded";
            if (!discount.HasValue && benefit != null)
            {
                discount = Value("discount_fee_amount", "DiscountedFeeAmount")?.ToObject<decimal?>();
                if (discount.HasValue && finalFee.HasValue) original = finalFee + discount;
                evidence = "legacy recorded discount";
            }
            bool valid = original.HasValue && finalFee.HasValue && discount.HasValue &&
                original >= 0 && finalFee >= 0 && discount >= 0 && original == finalFee + discount &&
                (discount == 0 || (benefit != null && SameRunway(benefit.Runway, runway) &&
                 benefit.OrganizationID == (string)record["AccountID"] && benefit.DiscountTarget == "platform_fee"));
            // Covered fees use the separate markup schedule; the nominal promo snapshot
            // alone does not establish a realized discount on that schedule.
            if ((bool?)record["PayerCoverAmount"] == true) valid = false;
            if (!valid) { original = null; discount = null; finalFee = null; evidence = "unavailable"; }
            // Journal has no authoritative currency column. Do not assume USD from country.
            string currency = ((string)(fee?["currency"] ?? fee?["Currency"]) ?? "").ToUpperInvariant();
            if (currency.Length != 3 || !currency.All(char.IsLetter)) currency = "UNKNOWN";
            return new {
                id = (string)record["TransactionID"], organization_id = (string)record["AccountID"],
                organization = (string)record["AccountName"] ?? (string)record["AccountID"],
                date = DateTime.SpecifyKind(date.Value, DateTimeKind.Utc), channel = (string)record["SourceReference"],
                status = (string)record["StatusState"] ?? "unknown", currency, record_kind = "platform_fee",
                original_fee = original, discount_amount = discount, final_fee = finalFee, evidence,
                promo_id = benefit?.PromoCodeID ?? "", promo_code = benefit?.Code ?? "",
                benefit_start = benefit?.StartDateUtc, benefit_end = benefit?.EndDateUtc,
            };
        }

        public static async Task<PromoDashboardPage> ReadPageAsync(IAmazonDynamoDB db, string runway,
            string timeZone, string cursor, DateTime now, CancellationToken cancellationToken = default, bool inventoryOnly = false, string organizationId = null)
        {
            if (string.IsNullOrWhiteSpace(runway)) throw ResponseStatusFactory.Forbidden("Environment is required.");
            var inventoryOwner = PlatformOwner;
            if (inventoryOnly && !string.IsNullOrWhiteSpace(organizationId))
            {
                if (!Guid.TryParseExact(organizationId.Trim(), "D", out var parsedOwner))
                    throw ResponseStatusFactory.BadRequest("A valid organization ID is required.");
                inventoryOwner = parsedOwner.ToString("D");
            }
            var position = new Cursor { Runway = runway, AsOf = now };
            if (!string.IsNullOrEmpty(cursor))
            {
                try
                {
                    if (cursor.Length > 4096) throw new FormatException();
                    position = JsonConvert.DeserializeObject<Cursor>(Encoding.UTF8.GetString(Convert.FromBase64String(cursor)));
                    if (position == null || position.Runway != runway ||
                        (position.Phase != "Journal" && position.Phase != "PromoCodeBenefit" && !UsageTables.Contains(position.Phase)) ||
                        position.AsOf.Kind != DateTimeKind.Utc || position.AsOf > now || position.AsOf < now.AddHours(-1) ||
                        (position.Key?.Length ?? 0) > 1024 || (position.SortKey?.Length ?? 0) > 256) throw new FormatException();
                }
                catch (Exception ex) when (ex is FormatException || ex is JsonException || ex is ArgumentException)
                { throw ResponseStatusFactory.BadRequest("Invalid or expired promo dashboard cursor. Refresh the dashboard."); }
            }
            // Promo ownership is separate from the redeeming organization's journal account.
            var platformCodes = new HashSet<string>(StringComparer.Ordinal);
            var inventory = new List<object>();
            Dictionary<string, AttributeValue> codeKey = null;
            do
            {
                var codes = await db.QueryAsync(new QueryRequest {
                    TableName = "PromoCode", IndexName = "OrganizationID-index",
                    KeyConditionExpression = "OrganizationID = :owner",
                    FilterExpression = "Runway = :runway OR Runway = :legacyRunway",
                    ProjectionExpression = "PromoCodeID, OrganizationID, Runway, Code, Description, StatusState, StartDate, EndDate, CodeAttributes",
                    ExpressionAttributeValues = new() {
                        [":owner"] = new AttributeValue(inventoryOwner),
                        [":runway"] = new AttributeValue(runway),
                        [":legacyRunway"] = new AttributeValue(runway == "dev" ? "development" : runway)
                    }, ExclusiveStartKey = codeKey
                }, cancellationToken);
                foreach (var code in codes.Items)
                    if (code.TryGetValue("OrganizationID", out var owner) && owner.S == inventoryOwner &&
                        code.TryGetValue("Runway", out var environment) && (environment.S == runway || (runway == "dev" && environment.S == "development")) &&
                        code.TryGetValue("PromoCodeID", out var id) && !string.IsNullOrWhiteSpace(id.S)) { platformCodes.Add(id.S); var info = JObject.Parse(Document.FromAttributeMap(code).ToJson());
                        var attributes = info["CodeAttributes"] as JObject;
                        inventory.Add(new { id = id.S, code = (string)info["Code"] ?? id.S,
                            description = (string)info["Description"] ?? "", status = (string)info["StatusState"] ?? "unknown",
                            starts = info["StartDate"]?.ToObject<DateTime?>(), ends = info["EndDate"]?.ToObject<DateTime?>(),
                            discount_target = (string)(attributes?["DiscountTarget"] ?? attributes?["discount_target"]) ?? (string)(attributes?["Category"] ?? attributes?["promo_code_category"]) ?? "other",
                            percent_discount = (int?)(attributes?["PercentDiscount"] ?? attributes?["percent_discount"]),
                            duration_days = (int?)(attributes?["BenefitDurationDays"] ?? attributes?["benefit_duration_days"])
                        }); }
                codeKey = codes.LastEvaluatedKey;
            } while (codeKey?.Count > 0);
            if (inventoryOnly) return new PromoDashboardPage { as_of = position.AsOf, time_zone = timeZone ?? "", promo_codes = inventory };
            if (platformCodes.Count == 0) return new PromoDashboardPage { as_of = position.AsOf, time_zone = timeZone ?? "" };
            if (UsageTables.Contains(position.Phase)) { var usagePage = await ReadUsagePageAsync(db, position, timeZone, platformCodes, cancellationToken); usagePage.promo_codes = inventory; return usagePage; }
            bool journal = position.Phase == "Journal";
            Dictionary<string, AttributeValue> key = null;
            if (!string.IsNullOrEmpty(position.Key))
            {
                key = new() { [journal ? "JournalID" : "OrganizationKey"] = new AttributeValue(position.Key) };
                if (!journal) key["PromoCodeID"] = new AttributeValue(position.SortKey);
            }
            var scan = await db.ScanAsync(new ScanRequest {
                TableName = position.Phase, Limit = 250, ExclusiveStartKey = key,
                ConsistentRead = false,
                ProjectionExpression = journal ? "JournalID, TransactionID, AccountID, AccountName, AccountType, EntryType, #transaction, CreateDate, SourceReference, StatusState, Runway, ApplicationFee, PayerCoverAmount" : "OrganizationKey, PromoCodeID, #snapshot",
                ExpressionAttributeNames = journal ? new() { ["#transaction"] = "Transaction" } : new() { ["#snapshot"] = "Snapshot" },
                FilterExpression = journal ? "Runway = :runway OR Runway = :legacy" : null,
                ExpressionAttributeValues = journal ? new() { [":runway"] = new AttributeValue(runway), [":legacy"] = new AttributeValue(runway == "dev" ? "development" : runway) } : null,
            }, cancellationToken);
            var result = new PromoDashboardPage { as_of = position.AsOf, time_zone = timeZone ?? "", promo_codes = inventory };
            foreach (var item in scan.Items)
            {
                var record = JObject.Parse(Document.FromAttributeMap(item).ToJson());
                if (journal)
                {
                    var row = Map(record, runway, position.AsOf);
                    if (row != null && platformCodes.Contains((string)JObject.FromObject(row)["promo_id"])) result.transactions.Add(row);
                }
                else
                {
                    var benefit = JsonConvert.DeserializeObject<PromoCodeBenefit>((string)record["Snapshot"]);
                    if (benefit != null && platformCodes.Contains(benefit.PromoCodeID) && SameRunway(benefit.Runway, runway) && benefit.StartDateUtc <= position.AsOf &&
                        (string)record["OrganizationKey"] == PromoCodeBenefitService.OrganizationKey(benefit.Runway, benefit.OrganizationID) &&
                        (string)record["PromoCodeID"] == benefit.PromoCodeID) result.benefits.Add(benefit);
                }
            }
            if (scan.LastEvaluatedKey?.Count > 0)
            {
                position.Key = scan.LastEvaluatedKey[journal ? "JournalID" : "OrganizationKey"].S;
                position.SortKey = journal ? "" : scan.LastEvaluatedKey["PromoCodeID"].S;
            }
            else if (journal) { position.Phase = "PromoCodeBenefit"; position.Key = ""; position.SortKey = ""; }
            else { position.Phase = UsageTables[0]; position.Key = ""; position.SortKey = ""; }
            result.next_cursor = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(position)));
            return result;
        }
    }
}
