using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.QRCode.Model
{
    public class QRInfo : LambdaResponse
    {
        [JsonProperty("owner")]
        public string Owner { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_id")]
        public string OwnerID { get; set; } = DefaultValue.EMPTY_STRING;

        // account type of the owner: organization or individual
        [JsonProperty("owner_type")]
        public string OwnerType { get; set; } = AccountType.TypeToString(AccountType.Type.Organization);

        // qrcode type: offering/general fund or donate/campaign 
        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("redirect_url")]
        public string RedirectUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("small_logo_path")]
        public string SmallLogoPath { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("intake_rules")]
        public IntakeRules IntakeRules { get; set; } = null;

        [JsonProperty("campaign_url")]
        public string CampaignUrl { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class QROfferingInfo : QRInfo
    {
        [JsonProperty("location")]
        public string Location { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("collected_amount")]
        public decimal CollectedAmount { get; set; } = 0;

        [JsonProperty("gift_count")]
        public long GiftCount { get; set; } = 0;
    }

    public class QRDonateInfo : QROfferingInfo
    {
        [JsonProperty("campaign")]
        public string Campaign { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("goal_amount")]
        public decimal GoalAmount { get; set; } = 0;
    }

    public class GetQRInfoResponse
    {
        [JsonProperty("source_id")]
        public string SourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_type")]
        public int SourceType { get; set; } = 0;

#if false
        [JsonProperty("payer_cover_fee")]
        public FeeStructure PayerCoverFee { get; set; } = null;
#endif

        [JsonProperty("qr_info_data")]
        public string QRInfo { get; set; } = "";
    }
}
