using Amazon.Lambda.Core;
using ScanPay.AI.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Utility.Model;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ScanPay.QRCode.Model
{
    public static class CampaignRecommendationImages
    {
        public static async Task BindAsync(string recommendationID, string accountID, string campaignID, ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(recommendationID)) return;
            var recommendation = await DbCRUD<AIRecommendationDb>.ReadAsync(recommendationID, context);
            if (recommendation == null || recommendation.AccountID != accountID || recommendation.Channel != "campaign") return;
            await DbCRUD<AIRecommendationDb>.UpdateAsync(recommendationID, context,
                put: () => new AIRecommendationDb { PublishedResourceID = campaignID });
            await AttachAsync(recommendationID, context);
        }

        public static async Task AttachAsync(string recommendationID, ILambdaContext context)
        {
            // Read after binding/image completion so either ordering of those writes is safe.
            var recommendation = await DbCRUD<AIRecommendationDb>.ReadAsync(recommendationID, context);
            if (recommendation == null || recommendation.Channel != "campaign" || string.IsNullOrWhiteSpace(recommendation.PublishedResourceID)) return;
            var result = JsonConvert.DeserializeObject<AIRecommendationResult>(recommendation.ResultJson ?? "{}");
            var image = result?.Images?.FirstOrDefault(i => !string.IsNullOrWhiteSpace(i.ImageUri));
            if (image == null) return;
            var campaign = await DbCRUD<CampaignDb>.ReadAsync(recommendation.PublishedResourceID, context);
            if (campaign == null || campaign.AccountID != recommendation.AccountID) return;
            if (await GeneratedImageAttachment.AttachAsync<CampaignDb>("Campaign", "CampaignID", campaign.CampaignID,
                campaign.AccountID, campaign.ImageUrl, S3FileLocation.DEFAULT_CAMPAIGN_IMAGE, "campaign",
                recommendationID, image.ImageUri, context))
            {
                await CampaignOperation.RefreshCampaignCacheAsync(campaign.AccountID, context, false);
                // The original poster may have rendered before the generated artwork arrived.
                await QRCodeOperation.PutCreatePosterOnQueueAsync(new CreatePosterRequest
                {
                    AccountID = campaign.AccountID,
                    QRCodeID = campaign.CampaignID,
                    QRCodeType = QRCodeTypes.TypeToString(QRCodeTypes.Type.Campaign, context),
                    QRCodeUrl = campaign.QRCodeUrl,
                    ForceCreate = true,
                    TagID = "CampaignRecommendationImages"
                }, context, "CampaignRecommendationImages");
            }
        }
    }
}
