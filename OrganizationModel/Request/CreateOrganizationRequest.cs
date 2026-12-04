using Newtonsoft.Json;
using ScanPay.Account.Model;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Organization.Model
{
    public class CreateOrganizationRequest: CreateAccountBaseRequest
    {
        [JsonProperty("EIN")]
        public string EIN { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("billing_frequency")]
        public string BillingFrequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly);

        [JsonProperty("organization_info")]
        public OrganizationInfo OrganizationInfo{ get; set; } = null;

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("referral_code")]
        public string ReferralCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ignore_ein", NullValueHandling = NullValueHandling.Ignore)]
        public bool IgnoreEIN { get; set; } = false;

        [JsonProperty("fail_ein", NullValueHandling = NullValueHandling.Ignore)]
        public bool FailEIN { get; set; } = false;

        [JsonProperty("by_pass_api_lookup", NullValueHandling = NullValueHandling.Ignore)]
        public bool ByPassAPILookup { get; set; } = false;

        [JsonProperty("action_id")]
        public string ActionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_id")]
        public string EmailID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
