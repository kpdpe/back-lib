using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

int passed = 0;
void Check(bool ok, string name) { if (!ok) throw new Exception(name); passed++; }
Environment.SetEnvironmentVariable("DONATION_MEASUREMENT_ENABLED", null);
Environment.SetEnvironmentVariable("OPTIMIZATION_ENABLED", null);
using var db = new FakeDb();
var now = DateTimeOffset.UtcNow;
string session = Guid.NewGuid().ToString(), other = Guid.NewGuid().ToString();
Check(!DonationMeasurement.Enabled("dev", "org", "campaign"), "default disabled");
Check(!await DonationMeasurement.RegisterAsync(db, "dev", "org", "campaign", session, now, default), "global off prevents registration");
Check(db.Reads == 1 && db.Rows.Count == 0, "global off does not access storage");
Check(JsonConvert.DeserializeObject<IntakeSettings>("{}").Optimization == null, "legacy request omits consent");
Check(JsonConvert.DeserializeObject<IntakeSettings>("{\"optimization\":null}").Optimization == null, "null preserves consent");
Check(JsonConvert.DeserializeObject<IntakeSettings>("{\"optimization\":false}").Optimization == false, "explicit false survives parsing");
Check(JsonConvert.DeserializeObject<IntakeSettings>("{\"optimization\":true}").Optimization == true, "explicit true survives parsing");
Check(!DbCRUD<IntakeSettingsDb>.FromStorageAttributes(new() { ["IntakeSettingsID"] = new("campaign") }).Optimization, "missing stored consent defaults false");
Environment.SetEnvironmentVariable("DONATION_MEASUREMENT_ENABLED", "true");
Environment.SetEnvironmentVariable("DONATION_MEASUREMENT_SCOPES", "dev#org#campaign;prod#org#campaign;dev#foreign#campaign;dev#org#other");
Check(!await DonationMeasurement.RegisterAsync(db, "dev", "org", "campaign", session, now, default), "missing settings rejected");
db.Settings = DbCRUD<IntakeSettingsDb>.ToStorageAttributes(new IntakeSettingsDb { IntakeSettingsID = "campaign" });
Check(!await DonationMeasurement.RegisterAsync(db, "dev", "org", "campaign", session, now, default), "campaign default off");
db.Settings = DbCRUD<IntakeSettingsDb>.ToStorageAttributes(new IntakeSettingsDb { IntakeSettingsID = "campaign", Optimization = true });
Check(!await DbCRUD<IntakeSettingsDb>.TryCreateAsync(new IntakeSettingsDb { IntakeSettingsID = "campaign" }, null, db), "concurrent default creation cannot replace settings");
Check(DbCRUD<IntakeSettingsDb>.FromStorageAttributes(db.Settings).Optimization, "concurrent default creation preserves enabled consent");
db.RuntimeRow["DonationOptimizationEnabled"]=new(){BOOL=true};
Check(!await DonationMeasurement.RegisterAsync(db, "dev", "org", "campaign", session, now, default), "experiment switch prevents measurement");
db.RuntimeRow["DonationOptimizationEnabled"]=new(){BOOL=false};
Check(!await DonationMeasurement.RegisterAsync(db, "dev", "org", "unlisted", session, now, default), "unlisted campaign rejected");
Check(await DonationMeasurement.RegisterAsync(db, "dev", "org", "campaign", session, now, default), "register");
Check(await DonationMeasurement.RegisterAsync(db, "dev", "org", "campaign", session, now, default), "idempotent register");
Check(db.Rows.Count == 1, "one denominator row");
Check(!await DonationMeasurement.BindAsync(db,"prod","org","campaign",session,"tx","charge_card",25,false,now,default), "cross runway rejected");
Check(!await DonationMeasurement.BindAsync(db,"dev","foreign","campaign",session,"tx","charge_card",25,false,now,default), "cross tenant rejected");
Check(!await DonationMeasurement.BindAsync(db,"dev","org","other",session,"tx","charge_card",25,false,now,default), "cross campaign rejected");
Check(await DonationMeasurement.BindAsync(db,"dev","org","campaign",session,"tx","charge_card",25,false,now,default), "before payment binding");
Check(await DonationMeasurement.BindAsync(db,"dev","org","campaign",session,"tx","charge_card",25,false,now,default), "3DS retry idempotent");
await DonationMeasurement.RegisterAsync(db,"dev","org","campaign",other,now,default);
Check(!await DonationMeasurement.BindAsync(db,"dev","org","campaign",other,"tx","charge_card",25,false,now,default), "cannot rebind to another session");
Check(!await DonationMeasurement.BindAsync(db,"dev","org","campaign",session,"tx","charge_card",30,false,now,default), "cannot change principal");
Check(await DonationMeasurement.BindAsync(db,"dev","org","campaign",session,"ach-tx","ach",25,true,now,default), "unsupported method retained");
Check(!await DonationMeasurement.BindAsync(db,"dev","org","campaign",session,"expired","charge_card",25,false,now.AddDays(2),default), "expired session rejected");
Check(!await DonationMeasurement.RegisterAsync(db,"dev","org","campaign",session,now.AddDays(2),default), "retry cannot extend session window");
db.Settings = DbCRUD<IntakeSettingsDb>.ToStorageAttributes(new IntakeSettingsDb { IntakeSettingsID = "campaign", Optimization = false });
int rowsBeforeDisable = db.Rows.Count;
Check(!await DonationMeasurement.RegisterAsync(db, "dev", "org", "campaign", Guid.NewGuid().ToString(), now, default), "disable stops new sessions");
Check(!await DonationMeasurement.BindAsync(db,"dev","org","campaign",session,"disabled-tx","charge_card",25,false,now,default), "disable stops linking previously registered sessions");
Check(db.Rows.Count == rowsBeforeDisable, "disable does not write measurement rows");
Dictionary<string, AttributeValue> Amount(decimal top, object gift) => new() {
    ["Currency"]=new("usd"), ["Amount"]=new(){ N=top.ToString(System.Globalization.CultureInfo.InvariantCulture) },
    ["GivingRecord"]=new(JsonConvert.SerializeObject(gift)) };
var normal=Amount(25,new {amount=25m, tip_amount=2m, payer_cover_amount=1m});
Check(DonationMeasurement.ResolvePrincipal(normal) == new DonationMeasurement.PrincipalResult(25,"principal_matches"),"principal stays principal");
var legacy=Amount(28,new {amount=25m,tip_amount=2m,payer_cover_amount=1m});
string before=JsonConvert.SerializeObject(legacy);
Check(DonationMeasurement.ResolvePrincipal(legacy) == new DonationMeasurement.PrincipalResult(25,"legacy_total_in_amount"),"legacy total classified");
Check(JsonConvert.SerializeObject(legacy)==before,"normalization never modifies payment");
Check(DonationMeasurement.ResolvePrincipal(Amount(29,new {amount=25m,tip_amount=2m,payer_cover_amount=1m})).Amount==null,"unexplained mismatch not guessed");
normal.Remove("Currency"); Check(DonationMeasurement.ResolvePrincipal(normal).Amount==null,"no inferred USD");
Check(DonationMeasurement.ResolvePrincipal(Amount(28,new {amount=25m})).Amount==null,"missing adjustment fields not guessed");
Check(DonationMeasurement.ResolvePrincipal(Amount(25,new {amount="25"})).Amount==null,"malformed amount rejected");
Check(DonationMeasurement.ResolvePrincipal(Amount(25.001m,new {amount=25.001m})).Amount==null,"fractional USD cents unverified");
Console.WriteLine($"{passed} measurement-only checks passed; no provider or AWS calls.");

sealed class FakeDb : AmazonDynamoDBClient
{
    public Dictionary<string,Dictionary<string,AttributeValue>> Rows = new();
    public Dictionary<string,AttributeValue> Settings = new();
    public Dictionary<string,AttributeValue> RuntimeRow=new(){["DonationOptimizationEnabled"]=new(){BOOL=false},["DonationMeasurementEnabled"]=new(){BOOL=true}};
    public int Reads;
    public FakeDb() : base(new AnonymousAWSCredentials(), RegionEndpoint.USEast1) { }
    public override Task<PutItemResponse> PutItemAsync(PutItemRequest request, CancellationToken token=default)
    {
        if (request.TableName == "IntakeSettings") {
            if (request.ConditionExpression != "attribute_not_exists(#pk)") throw new Exception("Create must be conditional");
            if (Settings.Count > 0) throw new ConditionalCheckFailedException("Exists");
            Settings = request.Item;
            return Task.FromResult(new PutItemResponse());
        }
        if(request.TableName!="DonationMeasurement" || request.ConditionExpression!="attribute_not_exists(pk)") throw new Exception("Unsafe write");
        if(!Rows.TryAdd(request.Item["pk"].S,request.Item)) throw new ConditionalCheckFailedException("Exists");
        return Task.FromResult(new PutItemResponse());
    }
    public override Task<GetItemResponse> GetItemAsync(GetItemRequest request,CancellationToken token=default)
    {
        Reads++;
        token.ThrowIfCancellationRequested();
        if(request.TableName=="AppConfig") return Task.FromResult(new GetItemResponse{Item=request.Key["Environment"].S=="dev"?RuntimeRow:new()});
        if (request.TableName == "IntakeSettings") {
            if (request.ConsistentRead != true || !request.Key.ContainsKey("IntakeSettingsID")) throw new Exception("Consent must be read consistently");
            return Task.FromResult(new GetItemResponse { Item = Settings });
        }
        if(request.ConsistentRead!=true) throw new Exception("Read must be consistent");
        return Task.FromResult(new GetItemResponse {Item=Rows.GetValueOrDefault(request.Key["pk"].S)??new()});
    }
}
