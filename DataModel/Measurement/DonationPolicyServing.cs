using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model;

// Invoked only by a trusted server adapter. No existing intake handler calls this path.
public sealed class DonationPolicyServing(IAmazonDynamoDB db)
{
    const string Table = DonationMeasurement.Table;
    static string Text(Dictionary<string,AttributeValue> r,string k) => r.TryGetValue(k,out var v)?v.S??v.N??"":"";
    static void Require([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)] bool value) { if(!value) throw new InvalidOperationException("Policy unavailable."); }
    static readonly string[] Active = {"created","confirmed","activated","verified","onboarding","onboarded"};
    async Task<Dictionary<string,AttributeValue>> Read(string table,string key,string id,CancellationToken ct) =>
        (await db.GetItemAsync(new(){TableName=table,Key=new(){[key]=new(id)},ConsistentRead=true},ct)).Item??new();
    static TransactWriteItem Guard(string table,string key,string id,Dictionary<string,AttributeValue> row) =>
        DonationPolicyAdministration.Guard(table,key,id,row);
    public async Task<object> ReviewAsync(string subject,string runway,string organization,string campaign,CancellationToken ct)
    {
        DonationMeasurement.Scope(runway,organization,campaign);
        Require(subject==organization);
        var owner=await Read("Account","AccountID",organization,ct);
        var resource=await Read("Campaign","CampaignID",campaign,ct);
        Owner(owner,resource,runway,organization,campaign);
        var settings=await Read("IntakeSettings","IntakeSettingsID",campaign,ct);
        Require(Text(settings,"IntakeSettingsID")==campaign && Text(settings,"OrganizationID")==organization && Text(settings,"Runway")==runway);
        var pointer=await Read(Table,"pk",DonationMeasurement.Scope(runway,organization,campaign)+"#approved-policy-current",ct);
        // Read-only review is advisory. Publish re-reads and transactionally guards these values.
        return new { organization, campaign, settings_fingerprint=DonationPolicyAdministration.SettingsFingerprint(settings),
            expected_revision=pointer.Count==0?0:long.Parse(Text(pointer,"Revision")),
            settings=DbCRUD<IntakeSettingsDb>.FromStorageAttributes(settings), serving_authorized=false };
    }
    static void Owner(Dictionary<string,AttributeValue> owner,Dictionary<string,AttributeValue> campaign,string runway,string org,string id) {
        Require(Text(owner,"AccountID")==org && Text(owner,"AccountType")=="organization" && Text(owner,"Runway")==runway && Active.Contains(Text(owner,"AccountStatus")) &&
            Text(campaign,"CampaignID")==id && Text(campaign,"AccountID")==org && Text(campaign,"Runway")==runway);
    }
    static void Control(Dictionary<string,AttributeValue> row,string runway,string org,string? campaign) {
        Require(Text(row,"Kind")=="optimization_control" && Text(row,"Runway")==runway && Text(row,"OrganizationID")==org &&
            (campaign==null?!row.ContainsKey("CampaignID"):Text(row,"CampaignID")==campaign) && row.TryGetValue("Enabled",out var v)&&v.IsBOOLSet&&v.BOOL==true);
    }
    public async Task<object> DecideAsync(bool transportEnabled,string runway,string organization,string campaign,string session,
        bool donorInteracted,string keyVersion,byte[] secret,long now,CancellationToken ct)
    {
        object Baseline() => new {serving_authorized=false,mode="baseline",reason="decision_unavailable"};
        if(!transportEnabled || donorInteracted) return Baseline();
        try {
            Require(now>0 && now<=253402214399 && VerifiedOutcome.Id(keyVersion) && secret?.Length==32);
            var scope=DonationMeasurement.Scope(runway,organization,campaign); session=DonationMeasurement.Session(session);
            var globalKey=DonationOptimizationRuntime.Key(runway);
            var global=(await db.GetItemAsync(new(){TableName="AppConfig",Key=globalKey,ConsistentRead=true},ct)).Item;
            Require(DonationOptimizationRuntime.IsEnabled(global));
            var guards=new List<TransactWriteItem>{new(){ConditionCheck=new(){TableName="AppConfig",Key=globalKey,
                ConditionExpression="#flag = :on",ExpressionAttributeNames=new(){["#flag"]=DonationOptimizationRuntime.Flag},ExpressionAttributeValues=new(){[":on"]=new(){BOOL=true}}}}};
            async Task<Dictionary<string,AttributeValue>> Snapshot(string table,string key,string id) {
                var row=await Read(table,key,id,ct); Require(row.Count>0); guards.Add(Guard(table,key,id,row)); return row;
            }
            var owner=await Snapshot("Account","AccountID",organization);
            var resource=await Snapshot("Campaign","CampaignID",campaign); Owner(owner,resource,runway,organization,campaign);
            Control(await Snapshot(Table,"pk",runway+"#"+organization+"#optimization-control"),runway,organization,null);
            Control(await Snapshot(Table,"pk",scope+"#optimization-control"),runway,organization,campaign);
            var pointer=await Snapshot(Table,"pk",scope+"#approved-policy-current");
            Require(Text(pointer,"Kind")=="approved_policy_pointer" && Text(pointer,"Runway")==runway && Text(pointer,"OrganizationID")==organization && Text(pointer,"CampaignID")==campaign);
            var policyKey=Text(pointer,"PolicyKey"); Require(policyKey.StartsWith(scope+"#approved-policy#",StringComparison.Ordinal));
            var approved=await Snapshot(Table,"pk",policyKey);
            var policy=JsonConvert.DeserializeObject<DonationExperimentPolicy>(Text(approved,"Payload"))!;
            var hash=DonationExperiment.PolicyHash(policy);
            Require(policy.Runway==runway && policy.Organization==organization && policy.Campaign==campaign &&
                policyKey==scope+"#approved-policy#"+policy.Experiment+"#"+policy.PolicyVersion &&
                Text(approved,"Kind")=="approved_experiment_policy" && Text(approved,"ApprovedBy")==organization &&
                Text(approved,"PolicyHash")==hash && Text(pointer,"PolicyHash")==hash && Text(pointer,"SettingsFingerprint")==policy.SettingsFingerprint);
            var settings=await Snapshot("IntakeSettings","IntakeSettingsID",campaign);
            DonationPolicyAdministration.ValidateBaseline(policy,settings);
            // Include known absent attributes, so adding a field cannot bypass baseline invalidation.
            guards[^1]=DonationPolicyAdministration.Guard("IntakeSettings","IntakeSettingsID",campaign,settings,
                settings.Keys.Union(typeof(IntakeSettingsDb).GetProperties().Select(p=>p.Name)));
            var registered=await Snapshot(Table,"pk",scope+"#session#"+session);
            Require(Text(registered,"Kind")=="session" && Text(registered,"Runway")==runway && Text(registered,"OrganizationID")==organization &&
                Text(registered,"CampaignID")==campaign && Text(registered,"SessionID")==session && Text(registered,"Currency")=="USD");
            long expires=Math.Min(long.Parse(Text(registered,"SessionExpiresAt")),checked(now+86400)); Require(expires>now);
            string allocationKey=scope+"#serving-allocation#"+policy.Experiment+"#"+policy.AllocationVersion;
            string commitment=Convert.ToHexString(HMACSHA256.HashData(secret!,Encoding.UTF8.GetBytes(allocationKey)));
            var allocation=await Read(Table,"pk",allocationKey,ct);
            if(allocation.Count==0) {
                var row=DonationMeasurement.Key(allocationKey);row["Kind"]=new("serving_allocation");row["PolicyHash"]=new(hash);
                row["KeyVersion"]=new(keyVersion);row["KeyCommitment"]=new(commitment);
                guards.Add(new(){Put=new(){TableName=Table,Item=row,ConditionExpression="attribute_not_exists(pk)"}});
            } else {
                Require(Text(allocation,"Kind")=="serving_allocation" && Text(allocation,"PolicyHash")==hash && Text(allocation,"KeyVersion")==keyVersion && Text(allocation,"KeyCommitment")==commitment);
                guards.Add(Guard(Table,"pk",allocationKey,allocation));
            }
            // One immutable decision per session. A changed approved policy cannot silently reassign it.
            string assignmentKey=scope+"#serving-assignment#"+session;
            var saved=await Read(Table,"pk",assignmentKey,ct);
            DonationExperimentAssignment assignment;
            if(saved.Count==0) {
                var action=DonationExperiment.SelectOffline(policy,session,secret!);
                assignment=new(session,hash,policy,action.Id,action.ProbabilityBasisPoints,action.Holdout,keyVersion,
                    Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant(),expires);
                var row=DonationMeasurement.Key(assignmentKey);row["Kind"]=new("serving_assignment");
                row["Payload"]=new(VerifiedOutcome.Canonical(assignment));
                row["DecisionID"]=new(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(assignmentKey+"#"+hash))).ToLowerInvariant());
                row["VariantID"]=new(action.Id); row["PolicyVersion"]=new(policy.PolicyVersion);
                row["ModelVersion"]=new("policy:"+policy.PolicyVersion+":"+hash);
                row["CreatedAt"]=new(){N=now.ToString(System.Globalization.CultureInfo.InvariantCulture)};
                guards.Add(new(){Put=new(){TableName=Table,Item=row,ConditionExpression="attribute_not_exists(pk)"}});
            } else {
                Require(Text(saved,"Kind")=="serving_assignment");
                assignment=JsonConvert.DeserializeObject<DonationExperimentAssignment>(Text(saved,"Payload"))!;
                Require(assignment!=null && assignment.Unit==session && assignment.PolicyHash==hash && DonationExperiment.PolicyHash(assignment.Policy)==hash &&
                    assignment.KeyVersion==keyVersion && assignment.ExpiresAt>now && assignment.ExpiresAt<=expires &&
                    assignment.Receipt.Length==64 && assignment.Receipt.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f'));
                var expected=DonationExperiment.SelectOffline(policy,session,secret!);
                Require(assignment.ActionId==expected.Id && assignment.Holdout==expected.Holdout && assignment.PropensityBasisPoints==expected.ProbabilityBasisPoints);
                guards.Add(Guard(Table,"pk",assignmentKey,saved));
            }
            await db.TransactWriteItemsAsync(new(){TransactItems=guards},ct);
            return new {schema_version=1,serving_authorized=true,global_enabled=true,organization_enabled=true,campaign_enabled=true,
                organization_id=organization,campaign_id=campaign,measurement_session_id=session,settings_fingerprint=policy.SettingsFingerprint,
                currency=policy.Currency,allow_custom_amount=policy.AllowCustomAmount,frequency="onetime",mode=policy.Mode,
                decision_id=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(assignmentKey+"#"+hash))).ToLowerInvariant(),
                variant_id=assignment.ActionId,policy_version=policy.PolicyVersion,model_version="policy:"+policy.PolicyVersion+":"+hash,
                receipt=assignment.Receipt,policy_hash=hash,expires_at=assignment.ExpiresAt,minimum_minor=policy.MinimumMinor,maximum_minor=policy.MaximumMinor,
                action_id=assignment.ActionId,propensity_basis_points=assignment.PropensityBasisPoints,holdout=assignment.Holdout,
                actions=policy.Actions.Select(a=>new{id=a.Id,presets_minor=a.PresetsMinor,probability_basis_points=a.ProbabilityBasisPoints,holdout=a.Holdout}).ToArray()};
        } catch(Exception) { return Baseline(); }
    }
}
