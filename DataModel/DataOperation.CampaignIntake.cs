using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataModel.Model
{
    public partial class DataOperation
    {
        private static string CampaignIntakeVersionKey(string campaignID, string version) => "campaign-intake:" + campaignID + ":" + version;

        public static async Task<CampaignIntakeConfiguration> PublishCampaignIntakeAsync(string campaignID, CampaignIntakeConfiguration requested, ILambdaContext context)
        {
            var campaign = await DonationIntakeOwner.ReadAsync(campaignID, context);
            if (campaign == null || campaign.Runway != GetAlias(context)) throw ResponseStatusFactory.BadRequest("A campaign is required for additional information.");
            var configuration = JsonConvert.DeserializeObject<CampaignIntakeConfiguration>(JsonConvert.SerializeObject(requested))!;
            CampaignIntakeValidation.ValidateConfiguration(configuration);
            var existing = await GetDataFieldsAsync(campaignID, context, false) ?? new List<DataField>();
            // Validate ownership of the whole batch before writing definitions.
            foreach (var field in configuration.Fields)
            {
                var stored = await DbCRUD<DataFieldDb>.ReadAsync(field.DataFieldID, context);
                if (stored != null && (stored.SourceID != campaignID || stored.Source != "campaign"))
                    throw ResponseStatusFactory.Forbidden("A question belongs to another source.");
                field.SourceID = campaignID;
            }
            foreach (var field in configuration.Fields)
            {
                if (existing.Any(item => item.DataFieldID == field.DataFieldID))
                    await UpdateDataFieldAsync(campaignID, field.DataFieldID, field, context);
                else
                    await CreateDataFieldAsync("campaign", campaignID, field, context, preserveIdentifier: true);
            }
            configuration.Version = Guid.NewGuid().ToString("D");
            configuration.PublishedAt = DateTime.UtcNow;
            await DbCRUD<IntakeSettingsDb>.CreateAsync(new IntakeSettingsDb {
                IntakeSettingsID = CampaignIntakeVersionKey(campaignID, configuration.Version),
                OrganizationID = campaign.AccountID,
                AdditionalInformation = configuration,
                Runway = GetAlias(context)
            }, context);
            return configuration;
        }

        public static async Task<List<DataFieldItem>> ValidateCampaignIntakeAsync(string organizationID, string campaignID, string version, List<DataFieldItem> answers, ILambdaContext context, decimal amount = 0, string frequency = "onetime")
        {
            var campaign = await DonationIntakeOwner.ReadAsync(campaignID, context);
            if (campaign == null || campaign.AccountID != organizationID || campaign.Runway != GetAlias(context))
                throw ResponseStatusFactory.BadRequest("Invalid campaign for this organization.");
            var current = await DbCRUD<IntakeSettingsDb>.ReadAsync(campaignID, context);
            var configuration = current?.AdditionalInformation;
            if (string.IsNullOrWhiteSpace(version))
            {
                if (configuration?.Enabled == true && configuration.Fields.Any(field => field.Enabled && (field.IntakeCondition == null || field.IntakeCondition.Eligible(amount, frequency))))
                    throw ResponseStatusFactory.BadRequest("Reload this donation form to answer the campaign questions.");
                return CampaignIntakeValidation.ValidateAnswers(null, answers);
            }
            if (!Guid.TryParse(version, out _)) throw ResponseStatusFactory.BadRequest("Invalid intake version.");
            var snapshot = await DbCRUD<IntakeSettingsDb>.ReadAsync(CampaignIntakeVersionKey(campaignID, version), context);
            configuration = snapshot?.AdditionalInformation;
            if (snapshot?.OrganizationID != organizationID || configuration == null || !configuration.Enabled ||
                configuration.Version != version || configuration.PublishedAt > DateTime.UtcNow || (current?.AdditionalInformation?.Version != version && configuration.PublishedAt < DateTime.UtcNow.AddHours(-24)))
                throw ResponseStatusFactory.BadRequest("This donation form has expired. Reload it before making a payment.");
            return CampaignIntakeValidation.ValidateAnswers(configuration, answers, amount, frequency);
        }
    }
}
