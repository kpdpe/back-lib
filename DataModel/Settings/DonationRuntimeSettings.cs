using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace ScanPay.DataModel.Model;

// Per-request snapshot. No process-wide cache or fallback to deployment enable flags.
public sealed record DonationRuntimeSettings
{
    public bool OptimizationEnabled { get; init; }
    public bool MeasurementEnabled { get; init; }
    public bool SessionRegistrationEnabled { get; init; }
    public bool PlatformEnabled { get; init; }
    public bool BaselineEnabled { get; init; }
    public bool PolicyServingEnabled { get; init; }
    public bool PolicyAdministrationEnabled { get; init; }
    public bool PolicyLineageEnabled { get; init; }
    public bool VerifiedOutcomesEnabled { get; init; }
    public string Runway { get; init; } = "";
    public bool Matches(string runway) => Runway != "" && Runway == DonationOptimizationRuntime.EnvironmentFor(runway);
    public static readonly string[] Fields = { "DonationOptimizationEnabled", "DonationMeasurementEnabled", "DonationMeasurementPlatformEnabled", "DonationMeasurementBaselineEnabled", "DonationPolicyServingEnabled", "DonationPolicyAdministrationEnabled", "DonationPolicyLineageEnabled", "DonationVerifiedOutcomesEnabled" };
    public static DonationRuntimeSettings Parse(string runway, Dictionary<string,AttributeValue>? row)
    {
        var environment = DonationOptimizationRuntime.EnvironmentFor(runway);
        if (environment == null || row == null) return new();
        bool On(string field) => row.TryGetValue(field,out var v) && v.IsBOOLSet && v.BOOL == true;
        // Baseline-only collection requires an explicitly false master flag, never an unknown value.
        bool optimizationOff = row.TryGetValue(Fields[0],out var master) && master.IsBOOLSet && master.BOOL == false;
        return new() { Runway=environment, OptimizationEnabled=On(Fields[0]),
            MeasurementEnabled=optimizationOff && On(Fields[1]),
            SessionRegistrationEnabled=On(Fields[1]) && (optimizationOff || On(Fields[0]) && On(Fields[4])), PlatformEnabled=On(Fields[2]),
            BaselineEnabled=optimizationOff && On(Fields[1]) && On(Fields[3]),
            PolicyServingEnabled=On(Fields[0]) && On(Fields[4]), PolicyAdministrationEnabled=On(Fields[5]),
            PolicyLineageEnabled=On(Fields[6]), VerifiedOutcomesEnabled=On(Fields[7]) };
    }
    public static async Task<DonationRuntimeSettings> ReadAsync(IAmazonDynamoDB db,string runway,CancellationToken ct=default, int readTimeoutMilliseconds=250)
    {
        if (DonationOptimizationRuntime.EnvironmentFor(runway)==null) return new();
        using var deadline=CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(TimeSpan.FromMilliseconds(Math.Clamp(readTimeoutMilliseconds, 250, 2000)));
        try {
            var names=Fields.Select((field,i)=>(field,key:"#f"+i)).ToDictionary(x=>x.key,x=>x.field);
            var response=await db.GetItemAsync(new GetItemRequest { TableName="AppConfig", Key=DonationOptimizationRuntime.Key(runway),
                ConsistentRead=true, ProjectionExpression=string.Join(",",names.Keys), ExpressionAttributeNames=names },deadline.Token).WaitAsync(deadline.Token);
            return Parse(runway,response.Item);
        } catch(Exception) { return new(); }
    }
}
