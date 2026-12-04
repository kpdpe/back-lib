using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.DataModel.Model;
using ScanPay.Referral.Model;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
    Console.WriteLine("PASS: " + message);
}

var now = new DateTime(2026, 10, 12, 19, 0, 0, DateTimeKind.Utc);
var editor = new OperationsAccess { Allowed = true, OrganizationID = "ordinary" };
Check(!PlatformCommissionDashboard.CanRead(editor, new AccountDb { AccountID = "ordinary", AccountType = "organization", Runway = "dev" }, "dev"), "Content editor access does not authorize platform financial reporting");
Check(PlatformCommissionDashboard.CanRead(new OperationsAccess { Allowed = true, IsPlatformOperator = true }, null, "dev"), "Verified platform operator is authorized");
Check(PlatformCommissionDashboard.CanRead(new OperationsAccess { Allowed = true, OrganizationID = "platform" }, new AccountDb { AccountID = "platform", AccountType = "organization", IsPlatformAccount = true, Runway = "dev" }, "dev"), "Delegated platform Operations organization is authorized");
Check(!PlatformCommissionDashboard.CanRead(new OperationsAccess { Allowed = true, OrganizationID = "platform" }, new AccountDb { AccountID = "platform", AccountType = "organization", IsPlatformAccount = true, Runway = "prod" }, "dev"), "Cross-environment organization is rejected");
var cursor = PlatformCommissionDashboard.WriteCursor("commission-1", now);
Check(PlatformCommissionDashboard.ReadCursor(cursor, now.AddMinutes(1)).AsOf == now, "Pagination retains the original time cutoff");
bool rejected = false;
try { PlatformCommissionDashboard.ReadCursor(cursor, now.AddHours(2)); } catch { rejected = true; }
Check(rejected, "Expired cursor is rejected");

var row = new ReferralCommissionDb { CommissionID = "one", ReferrerAccountID = "referrer", RefereeAccountID = "org", CommissionAmount = 12m, GrossAmount = 40m, CommissionRate = .3m, Currency = "EUR", Status = "pending", EarnedDate = now.AddDays(-20), AvailableDate = now.AddDays(2), Runway = "dev", EligibilityStatus = "blocked", EligibilityReason = "Referred nonprofit must be verified." };
var mapped = PlatformCommissionDashboard.Map(row, JObject.Parse("{\"AccountType\":\"organization\"}"), JObject.Parse("{\"DisplayName\":\"Example Partner\"}"), JObject.Parse("{\"Status\":\"failed\"}"), now);
Check(mapped.Referrer == "Example Partner" && mapped.Currency == "EUR" && mapped.Rate == .3m, "Mapping preserves names, currency and fractional rates");
Check(mapped.VerificationHold && mapped.PayoutFailed && mapped.NearingRelease, "Independent attention flags can coexist");
row.Status = "paid";
mapped = PlatformCommissionDashboard.Map(row, null, null, JObject.Parse("{\"Status\":\"failed\"}"), now);
Check(!mapped.PayoutFailed && !mapped.VerificationHold && !mapped.NearingRelease, "Settled commissions do not show stale attention flags");
row.Status = "pending";
using var db = new FakeDynamo(row);
var first = await PlatformCommissionDashboard.ReadPageAsync(db, "dev", "America/Los_Angeles", "", now);
Check(first.Commissions.Count == 1 && first.NextCursor.Length > 0, "First page is bounded and exposes continuation");
Check(db.EnvironmentFilter == "dev", "Server applies the environment filter");
Check(first.Commissions[0].Referrer == "referrer", "Missing metadata falls back to the scoped account ID");
var second = await PlatformCommissionDashboard.ReadPageAsync(db, "dev", "America/Los_Angeles", first.NextCursor, now.AddMinutes(1));
Check(second.Commissions.Count == 0 && second.NextCursor == "" && db.LastKey == "one", "Continuation reads the next page including empty completion");
Check(second.AsOf == first.AsOf, "Every page shares the time cutoff");
Console.WriteLine("All platform commission checks passed.");

sealed class FakeDynamo : AmazonDynamoDBClient
{
    private readonly ReferralCommissionDb row;
    public string EnvironmentFilter = "";
    public string LastKey = "";
    public FakeDynamo(ReferralCommissionDb row) : base(new BasicAWSCredentials("test", "test"), RegionEndpoint.USEast1) { this.row = row; }
    public override Task<ScanResponse> ScanAsync(ScanRequest request, CancellationToken cancellationToken = default)
    {
        EnvironmentFilter = request.ExpressionAttributeValues[":runway"].S;
        if (request.ExclusiveStartKey?.TryGetValue("CommissionID", out var key) == true)
        {
            LastKey = key.S;
            return Task.FromResult(new ScanResponse { Items = new(), LastEvaluatedKey = new() });
        }
        var foreign = new ReferralCommissionDb { CommissionID = "foreign", Runway = "prod", EarnedDate = row.EarnedDate };
        return Task.FromResult(new ScanResponse
        {
            Items = new() { Document.FromJson(JsonConvert.SerializeObject(row)).ToAttributeMap(), Document.FromJson(JsonConvert.SerializeObject(foreign)).ToAttributeMap() },
            LastEvaluatedKey = new() { ["CommissionID"] = new AttributeValue(row.CommissionID) },
        });
    }
    public override Task<BatchGetItemResponse> BatchGetItemAsync(BatchGetItemRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult(new BatchGetItemResponse { Responses = new Dictionary<string, List<Dictionary<string, AttributeValue>>>(), UnprocessedKeys = new() });
}
