using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model;

public sealed record DonationExperimentAction(string Id, long[] PresetsMinor, int ProbabilityBasisPoints, bool Holdout);
public sealed record DonationExperimentPolicy(string Runway, string Organization, string Campaign, string Experiment,
    string AllocationVersion, string PolicyVersion, string SettingsFingerprint, string Mode, string Currency,
    bool AllowCustomAmount, long MinimumMinor, long MaximumMinor, DonationExperimentAction[] Actions);
// These inputs are for offline evaluation, not a replacement for trusted authorization reads.
public sealed record DonationExperimentEligibility(bool Global, bool Organization, bool Campaign, bool Approved,
    bool DonorInteracted, string SettingsFingerprint);
public sealed record DonationExperimentAssignment(string Unit, string PolicyHash, DonationExperimentPolicy Policy,
    string ActionId, int PropensityBasisPoints, bool Holdout, string KeyVersion, string Receipt, long ExpiresAt)
{
    public bool ServingAuthorized => false;
}

// Offline P1 foundation only. The intake runtime remains baseline-only and never invokes this class.
public static class DonationExperiment
{
    static bool Id(string value) => VerifiedOutcome.Id(value);
    static bool Fingerprint(string value) => value?.Length==64 && value.All(c=>c is >= 'a' and <= 'f' or >= '0' and <= '9');
    public static void Validate(DonationExperimentPolicy policy)
    {
        if(policy==null)throw new ArgumentException("Missing policy.");
        DonationMeasurement.Scope(policy.Runway,policy.Organization,policy.Campaign);
        if(!Id(policy.Experiment)||!Id(policy.AllocationVersion)||!Id(policy.PolicyVersion)||!Fingerprint(policy.SettingsFingerprint)||
            policy.Mode is not ("AA" or "RandomizedExperiment") || policy.Currency!="usd" || !policy.AllowCustomAmount ||
            policy.MinimumMinor<=0 || policy.MaximumMinor<policy.MinimumMinor || policy.MaximumMinor>100000000 ||
            policy.Actions==null || policy.Actions.Length is <2 or >10)throw new ArgumentException("Invalid experiment policy.");
        if(policy.Actions.Any(a=>a==null || !Id(a.Id) || a.ProbabilityBasisPoints is <1 or >9999 || a.PresetsMinor==null ||
            a.PresetsMinor.Length is <1 or >5 || a.PresetsMinor.Any(n=>n<policy.MinimumMinor || n>policy.MaximumMinor) ||
            !a.PresetsMinor.SequenceEqual(a.PresetsMinor.Distinct().OrderBy(n=>n))))throw new ArgumentException("Invalid action bounds.");
        if(policy.Actions.Select(a=>a.Id).Distinct().Count()!=policy.Actions.Length || policy.Actions.Sum(a=>a.ProbabilityBasisPoints)!=10000 ||
            policy.Actions.Count(a=>a.Holdout)!=1 || policy.Actions.Single(a=>a.Holdout).ProbabilityBasisPoints is <100 or >5000)
            throw new ArgumentException("Invalid allocation vector.");
        if(policy.Mode=="AA" && policy.Actions.Any(a=>!a.PresetsMinor.SequenceEqual(policy.Actions[0].PresetsMinor)))
            throw new ArgumentException("A/A variants must present identical presets.");
    }
    static DonationExperimentPolicy Snapshot(DonationExperimentPolicy policy) =>
        policy with { Actions=policy.Actions.OrderBy(a=>a.Id,StringComparer.Ordinal).Select(a=>a with{PresetsMinor=a.PresetsMinor.ToArray()}).ToArray() };
    public static string PolicyHash(DonationExperimentPolicy policy) { Validate(policy); return VerifiedOutcome.Hash(VerifiedOutcome.Canonical(Snapshot(policy))); }
    static bool Eligible(DonationExperimentPolicy policy, DonationExperimentEligibility eligibility) =>
        eligibility.Global && eligibility.Organization && eligibility.Campaign && eligibility.Approved && !eligibility.DonorInteracted &&
        eligibility.SettingsFingerprint==policy.SettingsFingerprint;

    // Rejection sampling avoids modulo bias; probabilities are exact integer basis points.
    static int Bucket(byte[] secret,string domain,int bound)
    {
        ulong limit=(1UL<<32)/((ulong)bound)*(ulong)bound;
        for(int counter=0;counter<128;counter++) {
            var hash=HMACSHA256.HashData(secret,Encoding.UTF8.GetBytes(domain+"#"+counter));
            uint value=((uint)hash[0]<<24)|((uint)hash[1]<<16)|((uint)hash[2]<<8)|hash[3];
            if(value<limit)return (int)(value%(uint)bound);
        }
        throw new InvalidOperationException("Allocation unavailable.");
    }
    public static DonationExperimentAction SelectOffline(DonationExperimentPolicy policy,string unit,byte[] secret)
    {
        Validate(policy); unit=DonationMeasurement.Session(unit);
        if(secret==null || secret.Length<32)throw new ArgumentException("An explicit 256-bit allocation key is required.");
        var scope=DonationMeasurement.Scope(policy.Runway,policy.Organization,policy.Campaign);
        string domain=scope+"#"+policy.Experiment+"#"+policy.AllocationVersion+"#"+unit;
        var holdout=policy.Actions.Single(a=>a.Holdout);
        if(Bucket(secret,"holdout#"+domain,10000)<holdout.ProbabilityBasisPoints)return holdout with{PresetsMinor=holdout.PresetsMinor.ToArray()};
        int bucket=Bucket(secret,"action#"+domain,10000-holdout.ProbabilityBasisPoints),sum=0;
        foreach(var action in policy.Actions.Where(a=>!a.Holdout).OrderBy(a=>a.Id,StringComparer.Ordinal)) {
            sum+=action.ProbabilityBasisPoints;
            if(bucket<sum)return action with{PresetsMinor=action.PresetsMinor.ToArray()};
        }
        throw new InvalidOperationException("Invalid allocation.");
    }

    public static async Task<DonationExperimentAssignment?> AssignOfflineAsync(IAmazonDynamoDB db, DonationExperimentPolicy policy,
        DonationExperimentEligibility eligibility, string unit, string keyVersion, byte[] secret, long now, CancellationToken ct)
    {
        try {
            Validate(policy);
            if(!Eligible(policy,eligibility) || !Id(keyVersion) || secret==null || secret.Length<32 || now<=0 || now>253402214399)return null;
            ct.ThrowIfCancellationRequested();
            policy=Snapshot(policy); Validate(policy); unit=DonationMeasurement.Session(unit);
            string scope=DonationMeasurement.Scope(policy.Runway,policy.Organization,policy.Campaign);
            string allocationKey=scope+"#offline-allocation#"+policy.Experiment+"#"+policy.AllocationVersion;
            var holdout=policy.Actions.Single(a=>a.Holdout);
            string allocation=VerifiedOutcome.Canonical(new { policy.Experiment,policy.AllocationVersion,policy.SettingsFingerprint,
                holdout.Id,holdout.PresetsMinor,holdout.ProbabilityBasisPoints,keyVersion,
                keyCommitment=Convert.ToHexString(HMACSHA256.HashData(secret,Encoding.UTF8.GetBytes(allocationKey))) });
            await Immutable(db,allocationKey,"offline_experiment_allocation",policy,allocation,ct,now);
            await Immutable(db,scope+"#offline-policy#"+policy.Experiment+"#"+policy.PolicyVersion,"offline_experiment_policy",policy,VerifiedOutcome.Canonical(policy),ct,now);
            string key=scope+"#offline-assignment#"+policy.Experiment+"#"+policy.AllocationVersion+"#"+unit;
            var existing=await Read(db,key,ct);
            if(existing==null) {
                var action=SelectOffline(policy,unit,secret);
                var assignment=new DonationExperimentAssignment(unit,PolicyHash(policy),policy,action.Id,action.ProbabilityBasisPoints,action.Holdout,keyVersion,
                    Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant(),checked(now+86400));
                try { await db.PutItemAsync(new PutItemRequest{TableName=DonationMeasurement.Table,Item=Row(key,"offline_experiment_assignment",policy,VerifiedOutcome.Canonical(assignment),now),ConditionExpression="attribute_not_exists(pk)"},ct); }
                catch(ConditionalCheckFailedException) { /* A simultaneous winner owns the immutable assignment. */ }
                existing=await Read(db,key,ct);
            }
            if(existing==null)return null;
            var saved=JsonConvert.DeserializeObject<DonationExperimentAssignment>(existing);
            if(saved==null || saved.Unit!=unit || saved.ExpiresAt<=now || saved.KeyVersion!=keyVersion || saved.PolicyHash!=PolicyHash(saved.Policy) ||
                saved.Policy.Runway!=policy.Runway || saved.Policy.Organization!=policy.Organization || saved.Policy.Campaign!=policy.Campaign ||
                saved.Policy.Experiment!=policy.Experiment || saved.Policy.AllocationVersion!=policy.AllocationVersion || !Eligible(saved.Policy,eligibility) || !Fingerprint(saved.Receipt))return null;
            var chosen=saved.Policy.Actions.SingleOrDefault(a=>a.Id==saved.ActionId);
            if(chosen==null || chosen.ProbabilityBasisPoints!=saved.PropensityBasisPoints || chosen.Holdout!=saved.Holdout)return null;
            return saved;
        } catch(Exception) { return null; } // No durable decision => no usable assignment, including cancellation.
    }
    static Dictionary<string,AttributeValue> Row(string key,string kind,DonationExperimentPolicy policy,string payload,long now)=>new(){
        ["pk"]=new(key),["Kind"]=new(kind),["Runway"]=new(policy.Runway),["OrganizationID"]=new(policy.Organization),["CampaignID"]=new(policy.Campaign),
        ["SchemaVersion"]=new(){N="1"},["CreatedAt"]=new(){N=now.ToString(System.Globalization.CultureInfo.InvariantCulture)},["Payload"]=new(payload)};
    static async Task<string?> Read(IAmazonDynamoDB db,string key,CancellationToken ct) {
        var row=(await db.GetItemAsync(new GetItemRequest{TableName=DonationMeasurement.Table,Key=DonationMeasurement.Key(key),ConsistentRead=true},ct)).Item;
        return row!=null && row.TryGetValue("Payload",out var payload)?payload.S:null;
    }
    static async Task Immutable(IAmazonDynamoDB db,string key,string kind,DonationExperimentPolicy policy,string payload,CancellationToken ct,long now) {
        try { await db.PutItemAsync(new PutItemRequest{TableName=DonationMeasurement.Table,Item=Row(key,kind,policy,payload,now),ConditionExpression="attribute_not_exists(pk)"},ct); }
        catch(ConditionalCheckFailedException) { if(await Read(db,key,ct)!=payload)throw new InvalidOperationException("Immutable experiment conflict."); }
    }
}
