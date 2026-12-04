using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model;

public sealed record DonationPolicyCommand(string Operation, string OperationId, string Organization, string Campaign,
    long ExpectedRevision, bool? Enabled, DonationExperimentPolicy? Policy);
public sealed record DonationPolicyResult(long Revision, bool AlreadyApplied, bool ServingAuthorized = false);

// Source-only administration core. Caller identity must come from a trusted authorizer, never command JSON.
// Deliberately owner-only: AccessDonation/measurement consent is not publication authority.
public sealed class DonationPolicyAdministration(IAmazonDynamoDB db)
{
    const string Table=DonationMeasurement.Table;
    static readonly string[] Active={"created","confirmed","activated","verified","onboarding","onboarded"};
    static string Text(Dictionary<string,AttributeValue> row,string key)=>row.TryGetValue(key,out var v)?v.S??v.N??"":"";
    static string Scope(string runway,DonationPolicyCommand command)=>DonationMeasurement.Scope(runway,command.Organization,command.Campaign);
    static bool ControlEnabled(Dictionary<string,AttributeValue> row,string runway,string organization,string? campaign)=>
        Text(row,"Kind")=="optimization_control" && Text(row,"Runway")==runway && Text(row,"OrganizationID")==organization &&
        (campaign==null?!row.ContainsKey("CampaignID"):Text(row,"CampaignID")==campaign) &&
        row.TryGetValue("Enabled",out var v)&&v.IsBOOLSet&&v.BOOL==true;
    async Task<Dictionary<string,AttributeValue>> Read(string table,string key,string id,CancellationToken ct)=>
        (await db.GetItemAsync(new GetItemRequest{TableName=table,Key=new(){[key]=new(id)},ConsistentRead=true},ct)).Item??new();
    static JToken Value(AttributeValue value) {
        if(value.S!=null)return new JObject{["S"]=value.S};
        if(value.N!=null)return new JObject{["N"]=value.N};
        if(value.IsBOOLSet)return new JObject{["BOOL"]=value.BOOL};
        if(value.NULL==true)return new JObject{["NULL"]=true};
        if(value.M!=null)return new JObject{["M"]=Map(value.M)};
        if(value.L!=null)return new JObject{["L"]=new JArray(value.L.Select(Value))};
        if(value.SS!=null)return new JObject{["SS"]=new JArray(value.SS.OrderBy(x=>x,StringComparer.Ordinal))};
        throw new InvalidOperationException("Unsupported settings attribute.");
    }
    static JObject Map(Dictionary<string,AttributeValue> row)=>new(row.OrderBy(x=>x.Key,StringComparer.Ordinal).Select(x=>new JProperty(x.Key,Value(x.Value))));
    public static string SettingsFingerprint(Dictionary<string,AttributeValue> settings)=>
        VerifiedOutcome.Hash("policy-settings-v1#"+Map(settings).ToString(Formatting.None));

    public static void ValidateBaseline(DonationExperimentPolicy policy,Dictionary<string,AttributeValue> settings)
    {
        DonationExperiment.Validate(policy);
        var baseline=DbCRUD<IntakeSettingsDb>.FromStorageAttributes(settings);
        // Initial policy supports one-time USD only; frequency-specific serving requires its own contract.
        if(policy.SettingsFingerprint!=SettingsFingerprint(settings) || baseline.IntakeSettingsID!=policy.Campaign ||
            baseline.OrganizationID!=policy.Organization || baseline.Runway!=policy.Runway || !baseline.Optimization || !baseline.AllowCustomDonation ||
            baseline.AllowCurrencies?.Count!=1 || baseline.AllowCurrencies[0]!="USD" || baseline.DefaultFrequency!="onetime" ||
            baseline.RecurringFrequencies?.Count!=1 || baseline.RecurringFrequencies[0]!="onetime" ||
            baseline.MinimumDonationAmount*100!=policy.MinimumMinor || baseline.PredefinedAmounts==null ||
            baseline.PredefinedAmounts.Any(x=>x.Frequency!="onetime" || !string.IsNullOrWhiteSpace(x.Description) || x.Amount<=0 || x.Amount*100!=decimal.Truncate(x.Amount*100)))
            throw new InvalidOperationException("Baseline configuration is stale or outside the initial policy scope.");
        var actual=baseline.PredefinedAmounts.Select(x=>checked((long)(x.Amount*100))).ToArray();
        if(!actual.SequenceEqual(policy.Actions.Single(x=>x.Holdout).PresetsMinor))
            throw new InvalidOperationException("Holdout must exactly preserve baseline presets and order.");
    }

    internal static TransactWriteItem Guard(string table,string key,string id,Dictionary<string,AttributeValue> snapshot,IEnumerable<string>? fields=null)
    {
        var names=new Dictionary<string,string>();var values=new Dictionary<string,AttributeValue>();var expressions=new List<string>();
        foreach(var field in fields??snapshot.Keys) {
            string alias="#f"+names.Count,value=":v"+names.Count; names[alias]=field;
            if(snapshot.TryGetValue(field,out var stored)){values[value]=stored;expressions.Add(alias+" = "+value);}
            else expressions.Add("attribute_not_exists("+alias+")");
        }
        return new(){ConditionCheck=new(){TableName=table,Key=new(){[key]=new(id)},ConditionExpression=string.Join(" AND ",expressions),
            ExpressionAttributeNames=names,ExpressionAttributeValues=values}};
    }
    static Dictionary<string,AttributeValue> Row(string key,string kind,string runway,DonationPolicyCommand c,long now)=>new(){
        ["pk"]=new(key),["Kind"]=new(kind),["Runway"]=new(runway),["OrganizationID"]=new(c.Organization),["CampaignID"]=new(c.Campaign),
        ["CreatedAt"]=new(){N=now.ToString(System.Globalization.CultureInfo.InvariantCulture)},["SchemaVersion"]=new(){N="1"}};
    static TransactWriteItem Put(Dictionary<string,AttributeValue> row)=>new(){Put=new(){TableName=Table,Item=row,ConditionExpression="attribute_not_exists(pk)"}};

    public async Task<DonationPolicyResult> ExecuteAsync(string authenticatedSubject,string runway,DonationPolicyCommand command,long now,CancellationToken ct)
    {
        string scope=Scope(runway,command);
        if(authenticatedSubject!=command.Organization || !Guid.TryParseExact(command.OperationId,"D",out var operationId) || operationId==Guid.Empty ||
            command.ExpectedRevision<0 || command.ExpectedRevision>=long.MaxValue || now<=0 ||
            command.Operation is not ("organization_control" or "campaign_control" or "publish"))throw new InvalidOperationException("Invalid or unauthorized policy command.");
        var account=await Read("Account","AccountID",authenticatedSubject,ct);
        var campaign=await Read("Campaign","CampaignID",command.Campaign,ct);
        if(Text(account,"AccountID")!=authenticatedSubject || Text(account,"AccountType")!="organization" || Text(account,"Runway")!=runway || !Active.Contains(Text(account,"AccountStatus")) ||
            Text(campaign,"CampaignID")!=command.Campaign || Text(campaign,"AccountID")!=command.Organization || Text(campaign,"Runway")!=runway)
            throw new InvalidOperationException("Active campaign owner authorization required.");
        bool orgControl=command.Operation=="organization_control",publish=command.Operation=="publish";
        if(publish ? command.Policy==null || command.Enabled!=null : command.Enabled==null || command.Policy!=null)
            throw new InvalidOperationException("Ambiguous policy command.");
        string target=orgControl?runway+"#"+command.Organization+"#optimization-control":scope+(publish?"#approved-policy-current":"#optimization-control");
        string auditKey=target+"#audit#"+command.OperationId;
        string requestHash=VerifiedOutcome.Hash(VerifiedOutcome.Canonical(new{authenticatedSubject,runway,command}));
        var prior=await Read(Table,"pk",auditKey,ct);
        if(prior.Count>0) {
            if(Text(prior,"RequestHash")!=requestHash || Text(prior,"Kind")!="optimization_admin_audit" || Text(prior,"Actor")!=authenticatedSubject ||
                Text(prior,"Runway")!=runway || Text(prior,"OrganizationID")!=command.Organization)throw new InvalidOperationException("Operation identity conflict.");
            return new(long.Parse(Text(prior,"Revision")),true);
        }
        var current=await Read(Table,"pk",target,ct);
        long revision=current.Count==0?0:long.Parse(Text(current,"Revision"));
        if(revision!=command.ExpectedRevision)throw new InvalidOperationException("Stale policy/control revision.");
        long next=checked(revision+1);
        var row=Row(target,publish?"approved_policy_pointer":"optimization_control",runway,command,now);
        // Organization-wide controls must not appear to belong to whichever campaign was used for owner verification.
        if(orgControl)row.Remove("CampaignID");
        row["Revision"]=new(){N=next.ToString(System.Globalization.CultureInfo.InvariantCulture)};
        var writes=new List<TransactWriteItem>{
            Guard("Account","AccountID",authenticatedSubject,account,new[]{"AccountID","AccountType","AccountStatus","Runway"}),
            Guard("Campaign","CampaignID",command.Campaign,campaign,new[]{"CampaignID","AccountID","Runway"})};
        if(publish) {
            var policy=command.Policy!;
            if(policy.Runway!=runway || policy.Organization!=command.Organization || policy.Campaign!=command.Campaign)
                throw new InvalidOperationException("Policy scope mismatch.");
            var settings=await Read("IntakeSettings","IntakeSettingsID",command.Campaign,ct);
            ValidateBaseline(policy,settings);
            string hash=DonationExperiment.PolicyHash(policy);
            string versionKey=scope+"#approved-policy#"+policy.Experiment+"#"+policy.PolicyVersion;
            var saved=await Read(Table,"pk",versionKey,ct);
            if(saved.Count>0) {
                if(Text(saved,"PolicyHash")!=hash)throw new InvalidOperationException("Approved policy version is immutable.");
                writes.Add(Guard(Table,"pk",versionKey,saved,new[]{"PolicyHash","Payload"}));
            } else {
                var approved=Row(versionKey,"approved_experiment_policy",runway,command,now);
                approved["PolicyHash"]=new(hash);approved["Payload"]=new(VerifiedOutcome.Canonical(policy));approved["ApprovedBy"]=new(authenticatedSubject);
                writes.Add(Put(approved));
            }
            // All fields read for the fingerprint are checked in the same commit as approval.
            writes.Add(Guard("IntakeSettings","IntakeSettingsID",command.Campaign,settings,
                settings.Keys.Union(typeof(IntakeSettingsDb).GetProperties().Select(p=>p.Name))));
            row["PolicyKey"]=new(versionKey);row["PolicyHash"]=new(hash);row["SettingsFingerprint"]=new(policy.SettingsFingerprint);
        } else row["Enabled"]=new(){BOOL=command.Enabled!.Value};
        var update=new Put{TableName=Table,Item=row,ConditionExpression=revision==0?"attribute_not_exists(pk)":"#revision = :expected"};
        if(revision!=0){update.ExpressionAttributeNames=new(){["#revision"]="Revision"};update.ExpressionAttributeValues=new(){[":expected"]=new(){N=revision.ToString(System.Globalization.CultureInfo.InvariantCulture)}};}
        writes.Add(new(){Put=update});
        var audit=Row(auditKey,"optimization_admin_audit",runway,command,now);
        if(orgControl)audit.Remove("CampaignID");
        audit["Actor"]=new(authenticatedSubject);audit["Operation"]=new(command.Operation);audit["RequestHash"]=new(requestHash);
        audit["Revision"]=new(){N=next.ToString(System.Globalization.CultureInfo.InvariantCulture)};
        audit["Before"]=new(Map(current).ToString(Formatting.None));audit["After"]=new(Map(row).ToString(Formatting.None));
        writes.Add(Put(audit));
        // Durable conditional audit identity provides retry deduplication across process restarts.
        await db.TransactWriteItemsAsync(new(){TransactItems=writes},ct);
        return new(next,false);
    }

    // Inspection only. Even fully configured/approved policies do not authorize treatment serving yet.
    public async Task<object> InspectAsync(string runway,string organization,string campaign,CancellationToken ct)
    {
        try { return await InspectCoreAsync(runway,organization,campaign,ct); }
        catch(Exception) { return new{enabled=false,mode="baseline",reason="policy_unavailable",approved_policy_hash=(string?)null}; }
    }
    async Task<object> InspectCoreAsync(string runway,string organization,string campaign,CancellationToken ct)
    {
        string scope=DonationMeasurement.Scope(runway,organization,campaign);
        string reason="global_disabled"; DonationExperimentPolicy? policy=null;
        if(await DonationOptimizationRuntime.ReadRunwaySwitchAsync(db,runway,ct)) {
            var owner=await Read("Account","AccountID",organization,ct);
            var resource=await Read("Campaign","CampaignID",campaign,ct);
            if(Text(owner,"AccountID")!=organization || Text(owner,"AccountType")!="organization" || Text(owner,"Runway")!=runway || !Active.Contains(Text(owner,"AccountStatus")) ||
                Text(resource,"CampaignID")!=campaign || Text(resource,"AccountID")!=organization || Text(resource,"Runway")!=runway)
                throw new InvalidOperationException("Current policy ownership unavailable.");
            reason="organization_disabled";
            if(ControlEnabled(await Read(Table,"pk",runway+"#"+organization+"#optimization-control",ct),runway,organization,null)) {
                reason="campaign_disabled";
                if(ControlEnabled(await Read(Table,"pk",scope+"#optimization-control",ct),runway,organization,campaign)) {
                    reason="approved_policy_required";
                    var pointer=await Read(Table,"pk",scope+"#approved-policy-current",ct);
                    string key=Text(pointer,"PolicyKey");
                    if(key.StartsWith(scope+"#approved-policy#",StringComparison.Ordinal)) {
                        var record=await Read(Table,"pk",key,ct);
                        policy=JsonConvert.DeserializeObject<DonationExperimentPolicy>(Text(record,"Payload"));
                        if(Text(record,"Kind")!="approved_experiment_policy" || Text(record,"ApprovedBy")!=organization ||
                            Text(pointer,"Kind")!="approved_policy_pointer" || Text(pointer,"Runway")!=runway || Text(pointer,"OrganizationID")!=organization || Text(pointer,"CampaignID")!=campaign ||
                            policy==null || policy.Runway!=runway || policy.Organization!=organization || policy.Campaign!=campaign ||
                            Text(record,"PolicyHash")!=DonationExperiment.PolicyHash(policy) || Text(pointer,"PolicyHash")!=Text(record,"PolicyHash"))
                            throw new InvalidOperationException("Approved policy integrity failure.");
                        ValidateBaseline(policy,await Read("IntakeSettings","IntakeSettingsID",campaign,ct));
                        reason="serving_not_implemented";
                    }
                }
            }
        }
        return new{enabled=false,mode="baseline",reason,approved_policy_hash=policy==null?null:DonationExperiment.PolicyHash(policy)};
    }
}
