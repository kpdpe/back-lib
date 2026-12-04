using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.PromoCode.Model;
using ScanPay.Utility.Model;
using ServiceStack.Aws.DynamoDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

int checks = 0;
void Check(bool condition, string name) { if (!condition) throw new Exception(name); checks++; }
void Reject(Action action, string name)
{
    try { action(); } catch (ResponseStatusException) { checks++; return; }
    throw new Exception("Expected rejection: " + name);
}
var start = new DateTime(2024, 2, 29, 0, 0, 0, DateTimeKind.Utc);
var attributes = new PromoCodeAttributes { DiscountTarget = "platform_fee", BenefitDurationDays = 365, PercentDiscount = 50 };
var promo = new PromoCodeDb { PromoCodeID = "promo", OrganizationID = AppConfigSettings.MASTER_ACCOUNT_ID, Code = "HALFFEE", CodeAttributes = attributes, StatusState = "active", Runway = "development", UsageType = "multiple_use" };
Check(!PromoCodeBenefitRules.IsBenefit(new PromoCodeAttributes { PercentDiscount = 50 }), "Legacy not enrolled");
PromoCodeBenefitRules.Validate(new PromoCodeAttributes { Count = 12, PercentDiscount = 50 });
var benefit = PromoCodeBenefitRules.Activate(promo, "org", "development", start);
Check(benefit.EndDateUtc == start.AddDays(365), "365 elapsed days, not calendar year or cycles");
Check(PromoCodeBenefitRules.Discount(benefit, 10, start.AddTicks(-1)) == 0, "Before activation");
Check(PromoCodeBenefitRules.Discount(benefit, 10, start) == 5, "Start included");
Check(PromoCodeBenefitRules.Discount(benefit, 10, benefit.EndDateUtc.AddTicks(-1)) == 5, "Last instant included");
Check(PromoCodeBenefitRules.Discount(benefit, 10, benefit.EndDateUtc) == 0, "End excluded");
Check(PromoCodeBenefitRules.Discount(benefit, 0.01m, start) == 0.01m, "Currency rounding capped");
Check(PromoCodeBenefitRules.Discount(benefit, -1, start) == 0, "No negative discount");
attributes.PercentDiscount = 25;
attributes.BenefitDurationDays = 10;
Check(benefit.PercentDiscount == 50 && benefit.EndDateUtc == start.AddDays(365), "Terms snapshotted");
var fee = new ApplicationFee { PlatformFee = 10, ProcessorFee = 3, FeeAmount = 13, MarkupFeeAmount = 4, TipAmount = 2 };
PromoCodeBenefitRules.ApplyToFee(fee, benefit, start);
Check(fee.PlatformFee == 5 && fee.FeeAmount == 8 && fee.DiscountedFeeAmount == 5, "Only platform fee reduced");
Check(fee.OriginalPlatformFee == 10 && fee.PlatformFeePromoDiscountAmount == 5, "Original fee and actual discount persisted explicitly");
var restoredFee = JsonConvert.DeserializeObject<ApplicationFee>(JsonConvert.SerializeObject(fee));
Check(restoredFee.OriginalPlatformFee == 10 && restoredFee.PlatformFeePromoDiscountAmount == 5, "Audit amounts survive JSON round trip");
Check(fee.ProcessorFee == 3 && fee.MarkupFeeAmount == 4 && fee.TipAmount == 2, "Other fee components preserved");
PromoCodeBenefitRules.ApplyToFee(fee, benefit, benefit.EndDateUtc.AddDays(1));
Check(fee.PlatformFee == 5 && fee.FeeAmount == 8, "Finalized fee reused on retry");
var auditRecord = Newtonsoft.Json.Linq.JObject.FromObject(new {
    JournalID = "tx", TransactionID = "tx", Runway = "development", EntryType = "credit", Transaction = "payment",
    AccountType = "organization", AccountID = "org", AccountName = "Test", CreateDate = start, StatusState = "success",
    SourceReference = "donate", ApplicationFee = fee
});
var audit = Newtonsoft.Json.Linq.JObject.FromObject(PlatformPromoDashboard.Map(auditRecord, "development", start));
Check((decimal)audit["original_fee"] == 10 && (decimal)audit["discount_amount"] == 5, "Dashboard uses persisted fee amounts");
Check(PlatformPromoDashboard.Map(auditRecord, "production", start) == null, "Dashboard environment isolation");
auditRecord["EntryType"] = "debit";
Check(PlatformPromoDashboard.Map(auditRecord, "development", start) == null, "Payer journal not double counted");
auditRecord["EntryType"] = "credit";
auditRecord["ApplicationFee"] = null;
audit = Newtonsoft.Json.Linq.JObject.FromObject(PlatformPromoDashboard.Map(auditRecord, "development", start));
Check(audit["discount_amount"].Type == Newtonsoft.Json.Linq.JTokenType.Null, "Missing fees not treated as zero");
var normal = new ApplicationFee { PlatformFee = 10, ProcessorFee = 3, FeeAmount = 13 };
PromoCodeBenefitRules.ApplyToFee(normal, benefit, benefit.EndDateUtc);
Check(normal.PlatformFee == 10 && normal.PlatformFeePromoBenefit == null, "Normal fees resume");
Reject(() => PromoCodeBenefitRules.RejectTransactionDiscount(attributes), "Cannot discount purchase amount");
Reject(() => PromoCodeBenefitRules.Validate(new PromoCodeAttributes { DiscountTarget = "platform_fee" }), "Missing duration");
foreach (int days in new[] { 0, -1, 36501 })
    Reject(() => PromoCodeBenefitRules.Validate(new PromoCodeAttributes { DiscountTarget = "platform_fee", BenefitDurationDays = days, PercentDiscount = 50 }), "Duration range");
foreach (int percent in new[] { 0, -1, 101 })
    Reject(() => PromoCodeBenefitRules.Validate(new PromoCodeAttributes { DiscountTarget = "platform_fee", BenefitDurationDays = 365, PercentDiscount = percent }), "Percentage range");
promo.StartDate = start.AddDays(1);
Reject(() => PromoCodeBenefitRules.Activate(promo, "org", "development", start), "Redemption not started");
promo.StartDate = null; promo.EndDate = start;
Reject(() => PromoCodeBenefitRules.Activate(promo, "org", "development", start), "Redemption ended");
promo.EndDate = null; promo.StatusState = "inactive";
Reject(() => PromoCodeBenefitRules.Activate(promo, "org", "development", start), "Inactive promo");
promo.StatusState = "active";
Reject(() => PromoCodeBenefitRules.Activate(promo, "org", "production", start), "Environment isolation");
Check(PromoCodeBenefitService.OrganizationKey("dev", "org") != PromoCodeBenefitService.OrganizationKey("prod", "org"), "Partition isolation");

using var fake = new FakeDynamo(promo);
var schema = new PocoDynamo(fake);
schema.RegisterTable<PromoCodeBenefitDb>();
var metadata = schema.GetTableMetadata<PromoCodeBenefitDb>();
Check(metadata.Name == "PromoCodeBenefit", "Existing table name preserved");
Check(metadata.HashKey.Name == "OrganizationKey" && metadata.RangeKey.Name == "PromoCodeID", "Existing composite key schema preserved");
var service = new PromoCodeBenefitService(fake);
var activated = await service.ActivateAsync("org", "promo", null);
Check(fake.Writes == 1 && fake.LastWrite.TransactItems.Count == 3, "Atomic benefit, promo limit, organization existence");
Check(fake.Saved.Count == 3 && fake.Saved["OrganizationKey"].S == PromoCodeBenefitService.OrganizationKey("development", "org") && fake.Saved["PromoCodeID"].S == "promo", "Existing three-attribute wire format preserved");
Check(JsonConvert.DeserializeObject<PromoCodeBenefit>(fake.Saved["Snapshot"].S).StartDateUtc == activated.StartDateUtc, "Snapshot remains JSON string");
var repeated = await service.ActivateAsync("org", "promo", null);
Check(fake.Writes == 1 && repeated.StartDateUtc == activated.StartDateUtc, "Repeat activation does not restart");
fake.Saved["Snapshot"].S = JsonConvert.SerializeObject(benefit); // Already expired.
repeated = await service.ActivateAsync("org", "promo", null);
Check(fake.Writes == 1 && repeated.StartDateUtc == start, "Expired activation cannot restart");
fake.Saved = null; fake.CancelWithWinner = true;
repeated = await service.ActivateAsync("org", "promo", null);
Check(repeated != null && fake.Writes == 2, "Concurrent winner returned after conditional conflict");
fake.CancelWithWinner = false;
fake.QueryBenefits = new[] { activated, new PromoCodeBenefit { OrganizationID = "org", PromoCodeID = "better", Runway = "development", PercentDiscount = 75, StartDateUtc = DateTime.UtcNow.AddDays(-1), EndDateUtc = DateTime.UtcNow.AddDays(1) } };
var best = await service.BestBenefitAsync("org", "development", 10, DateTime.UtcNow);
Check(best.PromoCodeID == "better", "Best discount selected without stacking");
promo.UsageType = "multiple_use_limit"; promo.UsageRemaining = 1;
using (var limited = new FakeDynamo(promo))
{
    await new PromoCodeBenefitService(limited).ActivateAsync("org", "promo", null);
    var usageUpdate = limited.LastWrite.TransactItems[1].Update;
    Check(usageUpdate.ConditionExpression.Contains("#remaining >= :one") && usageUpdate.UpdateExpression.Contains("#remaining - :one"), "Usage limit consumed atomically on activation");
}
promo.UsageType = "single_use";
using (var single = new FakeDynamo(promo))
{
    await new PromoCodeBenefitService(single).ActivateAsync("org", "promo", null);
    Check(single.LastWrite.TransactItems[1].Update.ExpressionAttributeValues[":claimed"].S == "claimed", "Single use claimed in same transaction");
}
promo.UsageType = "time_box";
using (var timed = new FakeDynamo(promo))
{
    await new PromoCodeBenefitService(timed).ActivateAsync("org", "promo", null);
    Check(timed.LastWrite.TransactItems[1].ConditionCheck != null, "Time-box activation checks definition without consuming a cycle");
}
using (var conflict = new FakeDynamo(promo) { CancelWithoutWinner = true })
{
    try { await new PromoCodeBenefitService(conflict).ActivateAsync("org", "promo", null); throw new Exception("Conflict unexpectedly succeeded"); }
    catch (ResponseStatusException) { Check(conflict.Saved == null, "Failed transaction grants no benefit"); }
}
Console.WriteLine($"Passed {checks} promo benefit checks (no AWS requests).");

sealed class FakeDynamo : AmazonDynamoDBClient
{
    public Dictionary<string, AttributeValue> Saved;
    public int Writes;
    public TransactWriteItemsRequest LastWrite;
    public bool CancelWithWinner;
    public bool CancelWithoutWinner;
    public PromoCodeBenefit[] QueryBenefits = Array.Empty<PromoCodeBenefit>();
    private readonly Dictionary<string, AttributeValue> promo;
    public FakeDynamo(PromoCodeDb source) : base(new BasicAWSCredentials("test", "test"), RegionEndpoint.USEast1)
    {
        // ServiceStack is the production serializer for PromoCodeDb nested fields.
        var db = new PocoDynamo(this);
        db.RegisterTable<PromoCodeDb>();
        promo = db.Converters.ToAttributeValues(db, source, db.GetTableMetadata<PromoCodeDb>());
    }
    public override Task<GetItemResponse> GetItemAsync(GetItemRequest request, CancellationToken token = default) =>
        Task.FromResult(new GetItemResponse { Item = request.TableName == "PromoCode" ? promo : Saved });
    public override Task<TransactWriteItemsResponse> TransactWriteItemsAsync(TransactWriteItemsRequest request, CancellationToken token = default)
    {
        Writes++; LastWrite = request;
        if (CancelWithoutWinner) throw new TransactionCanceledException("simulated usage/definition conflict");
        // Verify every expression name/value is referenced (Dynamo rejects unused ones).
        var check = request.TransactItems[1].ConditionCheck;
        if (check != null)
        {
            foreach (var name in check.ExpressionAttributeNames.Keys)
                if (!check.ConditionExpression.Contains(name)) throw new Exception("Unused expression name " + name);
            foreach (var value in check.ExpressionAttributeValues.Keys)
                if (!check.ConditionExpression.Contains(value)) throw new Exception("Unused expression value " + value);
        }
        Saved = request.TransactItems[0].Put.Item;
        if (CancelWithWinner) throw new TransactionCanceledException("simulated concurrent activation");
        return Task.FromResult(new TransactWriteItemsResponse());
    }
    public override Task<QueryResponse> QueryAsync(QueryRequest request, CancellationToken token = default) => Task.FromResult(new QueryResponse
    {
        Items = QueryBenefits.Select(x => new Dictionary<string, AttributeValue> { ["Snapshot"] = new AttributeValue { S = JsonConvert.SerializeObject(x) } }).ToList()
    });
}
