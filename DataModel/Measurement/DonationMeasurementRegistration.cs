using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model;

// Shared collector for the dedicated measurement endpoint and the existing intake compatibility branch.
public static class DonationMeasurementRegistration
{
    public static string? ResolveOwner(CampaignDb? campaign, OfferingDb? offering, string runway, string id) {
        if (campaign != null) return campaign.CampaignID == id && campaign.Runway == runway ? campaign.AccountID : null;
        return offering != null && offering.OfferingID == id && offering.Runway == runway ? offering.AccountID : null;
    }
    private static async Task<string?> OwnerAsync(string id, string runway, ILambdaContext context) {
        var campaign = await DbCRUD<CampaignDb>.ReadConsistentAsync(id, context);
        var offering = campaign == null ? await DbCRUD<OfferingDb>.ReadConsistentAsync(id, context) : null;
        return ResolveOwner(campaign, offering, runway, id);
    }
    public static async Task<bool> RegisterAsync(string campaignID, string sessionID, ILambdaContext context, DonationSessionContext? sessionContext = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(campaignID) || string.IsNullOrWhiteSpace(sessionID)) return false;
            string runway = AWSBaseClass.GetAlias(context);
            using var configDb = new Amazon.DynamoDBv2.AmazonDynamoDBClient(new Amazon.DynamoDBv2.AmazonDynamoDBConfig { MaxErrorRetry = 0 });
            var runtime = await DonationRuntimeSettings.ReadAsync(configDb, runway, readTimeoutMilliseconds: 2000);
            if (!runtime.SessionRegistrationEnabled) { context.Logger.LogLine(runtime.Matches(runway) ? "Measurement registration disabled by runway configuration." : "Measurement registration configuration unavailable."); return false; }
            var organization = await OwnerAsync(campaignID, runway, context);
            if (string.IsNullOrWhiteSpace(organization) ||
                !DonationMeasurement.Enabled(runway, organization, campaignID, runtime)) return false;
            var settings = await DbCRUD<IntakeSettingsDb>.ReadConsistentAsync(campaignID, context);
            if (!DonationMeasurement.Consent(settings, runway, runtime) || settings.AllowCurrencies == null ||
                settings.AllowCurrencies.Count != 1 || settings.AllowCurrencies[0] != "USD") return false;
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            var db = configDb; // Reuse the connection warmed by the configuration read.
            return await DonationMeasurement.RegisterAsync(db, runway, organization, campaignID,
                sessionID, DateTimeOffset.UtcNow, timeout.Token, sessionContext);
        }
        catch (Exception)
        {
            context.Logger.LogLine("Donation measurement registration unavailable.");
            return false;
        }
    }
    public static async Task<object> BaselineAsync(string campaignID, string sessionID, string assignmentID,
        string receipt, System.Collections.Generic.List<BaselineMeasurementEvent>? events, ILambdaContext context, DonationSessionContext? sessionContext = null)
    {
        try
        {
            string runway = AWSBaseClass.GetAlias(context);
            using var configDb = new Amazon.DynamoDBv2.AmazonDynamoDBClient(new Amazon.DynamoDBv2.AmazonDynamoDBConfig { MaxErrorRetry = 0 });
            var runtime = await DonationRuntimeSettings.ReadAsync(configDb, runway, readTimeoutMilliseconds: 2000);
            if (!runtime.BaselineEnabled) { context.Logger.LogLine(runtime.Matches(runway) ? "Baseline registration disabled by runway configuration." : "Baseline registration configuration unavailable."); return new { recorded = false }; }
            var organization = await OwnerAsync(campaignID, runway, context);
            if (string.IsNullOrWhiteSpace(organization) || !BaselineMeasurement.Enabled(runway, organization, campaignID, runtime))
                return new { recorded = false };
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            var db = configDb; // Reuse the connection warmed by the configuration read.
            if (events != null)
            {
                bool accepted = await BaselineMeasurement.RecordAsync(db, runway, organization, campaignID, sessionID,
                    assignmentID, receipt, events, DateTimeOffset.UtcNow, timeout.Token);
                return new { recorded = accepted, schema_version = 2 };
            }
            var baseline = await BaselineMeasurement.RegisterAsync(db, runway, organization, campaignID, sessionID, DateTimeOffset.UtcNow, timeout.Token, sessionContext);
            if (baseline == null) context.Logger.LogLine("Baseline registration rejected by eligibility or session validation.");
            return new { recorded = baseline != null, schema_version = 2, baseline };
        }
        catch (Exception)
        {
            context?.Logger?.LogLine("Baseline measurement unavailable; checkout unchanged.");
            return new { recorded = false };
        }
    }

}
