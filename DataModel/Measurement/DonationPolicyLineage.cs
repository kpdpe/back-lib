using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model;

// Separate from baseline schema v2. Browser receipts prove assignment possession, not financial outcomes.
public static class DonationPolicyLineage
{
    static string Text(Dictionary<string,AttributeValue> row,string key) => row.TryGetValue(key,out var value)?value.S??value.N??"":"";
    public static DonationExperimentAssignment Assignment(Dictionary<string,AttributeValue> row,string runway,string org,string campaign,string session)
    {
        string scope=DonationMeasurement.Scope(runway,org,campaign);
        session=DonationMeasurement.Session(session);
        if(Text(row,"pk")!=scope+"#serving-assignment#"+session || Text(row,"Kind")!="serving_assignment") throw new InvalidOperationException("Invalid assignment identity.");
        var saved=JsonConvert.DeserializeObject<DonationExperimentAssignment>(Text(row,"Payload")) ?? throw new InvalidOperationException("Missing assignment.");
        DonationExperiment.Validate(saved.Policy);
        var action=saved.Policy.Actions.Single(a=>a.Id==saved.ActionId);
        if(saved.Unit!=session || saved.Policy.Runway!=runway || saved.Policy.Organization!=org || saved.Policy.Campaign!=campaign ||
            saved.PolicyHash!=DonationExperiment.PolicyHash(saved.Policy) || action.Holdout!=saved.Holdout || action.ProbabilityBasisPoints!=saved.PropensityBasisPoints ||
            saved.Receipt.Length!=64 || saved.Receipt.Any(c=>c is not (>= 'a' and <= 'f' or >= '0' and <= '9')))
            throw new InvalidOperationException("Invalid assignment lineage.");
        return saved;
    }
    public static async Task<bool> ExposeAsync(IAmazonDynamoDB db,bool enabled,string runway,string org,string campaign,string session,string receipt,long now,CancellationToken ct)
    {
        if(!enabled || now<=0) return false;
        try {
            string scope=DonationMeasurement.Scope(runway,org,campaign);session=DonationMeasurement.Session(session);
            async Task<Dictionary<string,AttributeValue>> Read(string key) => (await db.GetItemAsync(new(){TableName=DonationMeasurement.Table,Key=DonationMeasurement.Key(key),ConsistentRead=true},ct)).Item??new();
            string assignmentKey=scope+"#serving-assignment#"+session;
            var row=await Read(assignmentKey);var saved=Assignment(row,runway,org,campaign,session);
            if(saved.Receipt!=receipt || saved.ExpiresAt<=now || !long.TryParse(Text(row,"CreatedAt"),out var created) || created>now) return false;
            string key=scope+"#policy-exposure#"+session;
            var exposure=DonationMeasurement.Key(key);
            exposure["Kind"]=new("policy_exposure");exposure["SchemaVersion"]=new(){N="1"};
            exposure["PolicyHash"]=new(saved.PolicyHash);exposure["Receipt"]=new(receipt);
            exposure["CreatedAt"]=new(){N=now.ToString(System.Globalization.CultureInfo.InvariantCulture)};
            var prior=await Read(key);
            if(prior.Count>0) return Text(prior,"Kind")=="policy_exposure" && Text(prior,"PolicyHash")==saved.PolicyHash && Text(prior,"Receipt")==receipt;
            await db.TransactWriteItemsAsync(new(){TransactItems=new(){
                DonationPolicyAdministration.Guard(DonationMeasurement.Table,"pk",assignmentKey,row),
                new(){Put=new(){TableName=DonationMeasurement.Table,Item=exposure,ConditionExpression="attribute_not_exists(pk)"}}
            }},ct);
            return true;
        } catch(Exception) { return false; }
    }

    // Call only on server-fetched records and verified bindings. No public endpoint accepts this evidence.
    public static JObject Link(OutcomeWindow window,OutcomeBinding binding,Dictionary<string,AttributeValue> row,Dictionary<string,AttributeValue> exposure)
    {
        try {
            if(binding.Runway!=window.Runway || binding.Organization!=window.Organization || binding.Campaign!=window.Campaign) throw new InvalidOperationException();
            var saved=Assignment(row,window.Runway,window.Organization,window.Campaign,binding.Session);
            string scope=DonationMeasurement.Scope(window.Runway,window.Organization,window.Campaign);
            if(Text(exposure,"pk")!=scope+"#policy-exposure#"+binding.Session || Text(exposure,"Kind")!="policy_exposure" || Text(exposure,"SchemaVersion")!="1" ||
                Text(exposure,"Receipt")!=saved.Receipt || Text(exposure,"PolicyHash")!=saved.PolicyHash ||
                !long.TryParse(Text(row,"CreatedAt"),out var assignedAt) || !long.TryParse(Text(exposure,"CreatedAt"),out var exposedAt) ||
                assignedAt<=0 || exposedAt<assignedAt || exposedAt>=saved.ExpiresAt || exposedAt>=binding.CreatedAt || exposedAt>window.AsOf || binding.CreatedAt>=saved.ExpiresAt)
                throw new InvalidOperationException();
            return JObject.FromObject(new { transaction_id=binding.Transaction, linked=true, policy_hash=saved.PolicyHash,
                experiment=saved.Policy.Experiment, allocation_version=saved.Policy.AllocationVersion, action_id=saved.ActionId,
                propensity_basis_points=saved.PropensityBasisPoints, holdout=saved.Holdout, exposure_received_at=exposedAt,
                exposure_source="client_visibility_receipt", training_ready=false });
        } catch(Exception) { return JObject.FromObject(new {transaction_id=binding.Transaction,linked=false,reason="missing_or_invalid_policy_exposure",training_ready=false}); }
    }
}
