using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model;

// Independent runway switches. Never use cached
// presentation settings, request fields, or campaign measurement consent as authority.
public static class DonationOptimizationRuntime
{
    public const string AppName = "gany";
    public static string? EnvironmentFor(string? runway) => runway switch {
        "development" => "development", "dev" or "gany_dev" => "dev", "prod" or "gany_prod" => "prod", _ => null
    };
    public static Dictionary<string, AttributeValue> Key(string runway) => new() {
        ["AppName"] = new(AppName), ["Environment"] = new(EnvironmentFor(runway) ?? throw new ArgumentException("Unknown optimization runway"))
    };
    public const string Flag = "DonationOptimizationEnabled";

    public static bool IsEnabled(Dictionary<string, AttributeValue>? item) =>
        item != null && item.TryGetValue(Flag, out var value) &&
        value.IsBOOLSet && value.BOOL == true;

    public static async Task<bool> ReadRunwaySwitchAsync(IAmazonDynamoDB db, string runway, CancellationToken cancellationToken = default)
    {
        if (EnvironmentFor(runway) == null) return false;
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(TimeSpan.FromMilliseconds(250));
        try
        {
            var response = await db.GetItemAsync(new GetItemRequest
            {
                TableName = "AppConfig",
                Key = Key(runway),
                ProjectionExpression = "#flag",
                ExpressionAttributeNames = new() { ["#flag"] = Flag },
                ConsistentRead = true
            }, budget.Token).WaitAsync(budget.Token);
            return IsEnabled(response.Item);
        }
        catch (Exception) { return false; } // Unavailable, malformed or denied => ordinary intake.
    }

    public static async Task<DonationOptimizationState> EvaluateAsync(string runway = "")
    {
        try
        {
            using var db = new AmazonDynamoDBClient(new AmazonDynamoDBConfig { MaxErrorRetry = 0 });
            var runtime = await DonationRuntimeSettings.ReadAsync(db, runway);
            return new DonationOptimizationState { GlobalEnabled=runtime.OptimizationEnabled, Reason=runtime.OptimizationEnabled ? "approved_policy_required" : "global_disabled", MeasurementEnabled=runtime.MeasurementEnabled, MeasurementPlatformEnabled=runtime.PlatformEnabled, MeasurementBaselineEnabled=runtime.BaselineEnabled, MeasurementSessionEnabled=runtime.SessionRegistrationEnabled, PolicyServingEnabled=runtime.PolicyServingEnabled };
        }
        catch (Exception) { return Evaluate(false); }
    }

    // Compatibility entry point has no runway context, so it must never read another runway or the retired global row.
    public static Task<bool> ReadGlobalSwitchAsync(IAmazonDynamoDB db, CancellationToken cancellationToken = default) => Task.FromResult(false);

    // No approved decision policy exists yet. A master switch alone is never a
    // recommendation, measurement consent, or authority to modify donation terms.
    public static DonationOptimizationState Evaluate(bool globalEnabled) => new()
    {
        GlobalEnabled = globalEnabled,
        Reason = globalEnabled ? "approved_policy_required" : "global_disabled"
    };
}

public sealed class DonationOptimizationState
{
    [JsonProperty("measurement_session_enabled")] public bool MeasurementSessionEnabled { get; init; }
    [JsonProperty("policy_serving_enabled")] public bool PolicyServingEnabled { get; init; }
    [JsonProperty("measurement_enabled")] public bool MeasurementEnabled { get; init; }
    [JsonProperty("measurement_platform_enabled")] public bool MeasurementPlatformEnabled { get; init; }
    [JsonProperty("measurement_baseline_enabled")] public bool MeasurementBaselineEnabled { get; init; }
    [JsonProperty("global_enabled")] public bool GlobalEnabled { get; init; }
    [JsonProperty("enabled")] public bool Enabled => false;
    [JsonProperty("mode")] public string Mode => "baseline";
    [JsonProperty("reason")] public string Reason { get; init; } = "global_disabled";
}
