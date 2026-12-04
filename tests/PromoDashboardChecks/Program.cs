using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.DataModel.Model;
using ScanPay.PromoCode.Model;
int count = 0;
void Check(bool value, string message) { if (!value) throw new Exception(message); count++; }
foreach (var json in new[] { "{}", "{\"queryStringParameters\":null}", "{\"queryStringParameters\":{}}" }) {
 var request = JObject.Parse(json);
 Check((string)(request["queryStringParameters"] as JObject)?["cursor"] == null, "First-page cursor accepts absent or JSON-null query parameters");
}
var pagedRequest = JObject.Parse("{\"queryStringParameters\":{\"cursor\":\"next\"}}");
Check((string)(pagedRequest["queryStringParameters"] as JObject)?["cursor"] == "next", "Continuation cursor is retained");
var now = DateTime.UtcNow;
var benefit = new PromoCodeBenefit { OrganizationID="org", PromoCodeID="promo", Code="HALF", Runway="dev", PercentDiscount=50, StartDateUtc=now.AddDays(-30), EndDateUtc=now.AddDays(335) };
var fee = new ApplicationFee { PlatformFee=10, FeeAmount=13, Currency="USD" };
PromoCodeBenefitRules.ApplyToFee(fee,benefit,now);
var auditRecord = JObject.FromObject(new { JournalID="tx", TransactionID="tx", EntryType="credit", Transaction="payment", AccountType="organization", AccountID="org", Runway="dev", CreateDate=now, StatusState="success", ApplicationFee=fee });
var row = JObject.FromObject(PlatformPromoDashboard.Map(auditRecord,"dev",now));
Check((decimal)row["original_fee"] == 10 && (decimal)row["discount_amount"] == 5 && (decimal)row["final_fee"] == 5,"Exact audit arithmetic");
Check((string)row["currency"] == "USD","Explicit currency");
auditRecord["PayerCoverAmount"] = true;
Check(JObject.FromObject(PlatformPromoDashboard.Map(auditRecord,"dev",now))["discount_amount"].Type == JTokenType.Null,"Covered markup is not assumed to be a realized discount");
auditRecord["PayerCoverAmount"] = false;
((JObject)auditRecord["ApplicationFee"]).Remove("original_platform_fee");
((JObject)auditRecord["ApplicationFee"]).Remove("platform_fee_promo_discount_amount");
row=JObject.FromObject(PlatformPromoDashboard.Map(auditRecord,"dev",now));
Check((decimal)row["original_fee"] == 10 && (string)row["evidence"] == "legacy recorded discount","Legacy reconstruction uses stored discount only");
Check(!PlatformPromoDashboard.CanRead(new OperationsAccess { Allowed=true },null,"dev"),"Ordinary account denied");
Check(PlatformPromoDashboard.CanRead(new OperationsAccess { Allowed=true,IsPlatformOperator=true },null,"dev"),"Operator allowed");
using var db=new FakeDb(benefit);
var first=await PlatformPromoDashboard.ReadPageAsync(db,"dev","America/Los_Angeles","",now);
Check(first.promo_codes.Count==1,"Unused owned promo code appears without transactions");
Check(first.transactions.Count==0 && first.next_cursor!="","Empty scan page still continues");
var second=await PlatformPromoDashboard.ReadPageAsync(db,"dev","America/Los_Angeles",first.next_cursor,now);
Check(db.LastKey=="last" && second.next_cursor!="","Scan cursor reused and benefit phase follows");
var third=await PlatformPromoDashboard.ReadPageAsync(db,"dev","America/Los_Angeles",second.next_cursor,now);
Check(db.SnapshotAliased,"Reserved Snapshot attribute is aliased in the live scan expression");
Check(third.benefits.Count==1 && third.next_cursor!="","Benefits include accounts without payments");
bool rejected=false;
try { await PlatformPromoDashboard.ReadPageAsync(db,"prod","UTC",first.next_cursor,now); } catch { rejected=true; }
Check(rejected,"Cross-environment cursor rejected");
using var foreignDb = new FakeDb(benefit, "other-account");
var foreignPage = await PlatformPromoDashboard.ReadPageAsync(foreignDb,"dev","UTC","",now);
Check(foreignPage.next_cursor=="" && foreignPage.transactions.Count==0 && foreignPage.benefits.Count==0,"Other promo owners are excluded before journal reads");
var historical = JObject.FromObject(new { TransactionID="old-tx", PayeeAccountID="redeemer", Runway="development", CreateDate=now.AddYears(-2), TotalAmount=100, StatusState="paid", AppliedPromoCodes=new[] { new { promo_code_id="promo", promo_code="HALF", discount_amount=50 }, new { promo_code_id="foreign", promo_code="OTHER", discount_amount=20 } } });
var usage = PlatformPromoDashboard.MapUsage(historical,"TicketOrder","dev",now,new HashSet<string>{"promo"}).Select(JObject.FromObject).ToList();
Check(usage.Count==1 && (string)usage[0]["organization_id"]=="redeemer", "Historical owner-matched usage preserves redeemer");
Check((decimal)usage[0]["usage_discount_amount"]==50 && usage[0]["discount_amount"].Type==JTokenType.Null,"Usage discounts do not become platform-fee discounts");
Check(!PlatformPromoDashboard.MapUsage(historical,"TicketOrder","prod",now,new HashSet<string>{"promo"}).Any(),"Historical DEV usage excluded from PROD");
((JObject)historical["AppliedPromoCodes"][0]).Remove("discount_amount");
Check(JObject.FromObject(PlatformPromoDashboard.MapUsage(historical,"TicketOrder","dev",now,new HashSet<string>{"promo"}).Single())["usage_discount_amount"].Type==JTokenType.Null,"Missing discount keeps transaction with null amount");
historical["PayerAccountID"]="00000000-0000-0000-0000-000000000000";
historical["TransactionType"]="promo_discount";
historical["ReferenceID"]=historical["AppliedPromoCodes"].ToString();
Check(PlatformPromoDashboard.MapUsage(historical,"PaymentTransaction","dev",now,new HashSet<string>{"promo"}).Count()==1,"Stored JSON promo-discount references are matched");
historical["PayeeAccountID"]="00000000-0000-0000-0000-000000000000";
historical["PayerAccountID"]="redeemer";
historical["PaymentRecord"]=JObject.FromObject(new { payment_record = new { amount=75, applied_promo_codes=new[] {new {promo_code_id="promo",promo_code="HALF",discount_amount=25}} } }).ToString();
var platformUsage=JObject.FromObject(PlatformPromoDashboard.MapUsage(historical,"PlatformPayment","dev",now,new HashSet<string>{"promo"}).Single());
Check((string)platformUsage["organization_id"]=="redeemer" && (decimal)platformUsage["payment_amount"]==75,"Platform payment snapshot preserves payer and recorded payment amount");
var phaseCursor = third.next_cursor; int remaining=0;
do { var page=await PlatformPromoDashboard.ReadPageAsync(db,"dev","UTC",phaseCursor,now); phaseCursor=page.next_cursor; remaining++; if(remaining>8) throw new Exception("Unbounded phases"); } while(phaseCursor!="");
Check(remaining==6,"All historical source phases finish");
Console.WriteLine($"Passed {count} promo dashboard checks (no AWS requests).");
sealed class FakeDb(PromoCodeBenefit benefit, string owner = "00000000-0000-0000-0000-000000000000"):AmazonDynamoDBClient(new AnonymousAWSCredentials(),new AmazonDynamoDBConfig { ServiceURL="http://localhost:1" }) {
 int calls; public string LastKey=""; public bool SnapshotAliased;
 public override Task<QueryResponse> QueryAsync(QueryRequest request,CancellationToken token=default) {
   if(request.TableName!="PromoCode") return Task.FromResult(new QueryResponse { Items=new() });
   if (request.IndexName != "OrganizationID-index" || request.ExpressionAttributeValues[":owner"].S != "00000000-0000-0000-0000-000000000000") throw new Exception("Incorrect promo owner scope");
   return Task.FromResult(new QueryResponse { Items=new() { new() { ["PromoCodeID"]=new AttributeValue("promo"), ["OrganizationID"]=new AttributeValue(owner), ["Runway"]=new AttributeValue("dev") } } });
 }
 public override Task<ScanResponse> ScanAsync(ScanRequest request,CancellationToken token=default) {
   if(request.TableName!="Journal" && request.TableName!="PromoCodeBenefit") return Task.FromResult(new ScanResponse { Items=new() });
   calls++;
   if(request.TableName=="PromoCodeBenefit") SnapshotAliased=request.ProjectionExpression.Contains("#snapshot") && request.ExpressionAttributeNames["#snapshot"]=="Snapshot";
   if(calls==1) return Task.FromResult(new ScanResponse { Items=new(), LastEvaluatedKey=new() { ["JournalID"]=new AttributeValue("last") } });
   if(calls==2) { LastKey=request.ExclusiveStartKey["JournalID"].S; return Task.FromResult(new ScanResponse { Items=new() }); }
   return Task.FromResult(new ScanResponse { Items=new() { new() { ["OrganizationKey"]=new AttributeValue(PromoCodeBenefitService.OrganizationKey("dev","org")), ["PromoCodeID"]=new AttributeValue("promo"), ["Snapshot"]=new AttributeValue(JsonConvert.SerializeObject(benefit)) } } });
 }
}
