using Newtonsoft.Json;
using ScanPay.Account.Model;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Organization.Model
{
    public class UpdateOrganizationRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("intake_rules")]
        public string IntakeRules { get; set; } = "{\"require_email\":false,\"require_tips\":true}";

        [JsonProperty("organization_profile")]
        public OrganizationProfile OrganizationProfile { get; set; } = null;

        [JsonProperty("accept_payment_settings")]
        public AcceptPaymentSettings AcceptPaymentSettings { get; set; } = null;

        [JsonProperty("fee_settings")]
        public FeeSettings FeeSettings { get; set; } = null;

        [JsonProperty("web_hook_setting")]
        public WebhookSetting WebhookSetting { get; set; } = null;

        [JsonProperty("business_settings")]
        public Hashtable BusinessSettingsTable { get; set; } = new Hashtable() {
            { BusinessSettings.SettingToString(BusinessSettings.Setting.AcceptTip), true },
            { BusinessSettings.SettingToString(BusinessSettings.Setting.RequireEmail), false }
        };

#if true
        [JsonProperty("subscription")]
        public string Subscription { get; set; } = SubscriptionType.TypeToString(SubscriptionType.Type.Start);

        [JsonProperty("geo_info")]
        public GeoInfo GeoInfo { get; set; } = null;

        [JsonProperty("referral_code")]
        public string ReferralCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_list_short_code")]
        public string ContactListShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("custom_channel_fees")]
        public Dictionary<string, FeeStructure> CustomChannelFees { get; set; } = null;

        [JsonProperty("custom_subscription")]
        public DataModel.Model.Subscription CustomSubscription { get; set; } = null;

        [JsonProperty("allow_external_sponsorship")]
        public bool AllowExternalSponsorship { get; set; } = true;

        [JsonProperty("call_to_action_buttons")]
        public CallToActionButtons CallToActionButtons { get; set; } = null;

        [JsonProperty("slug")]
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;
#endif

    }
}
