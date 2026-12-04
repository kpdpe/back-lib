using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public class CreateAccountPayloadData
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("first_name")]
        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country_code")]
        public string Country { get; set; } = CountryCode.TypeToCode(CountryCode.Type.US);

        [JsonProperty("currency_code")]
        public string Currency { get; set; } = CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("account_type")]
        public string Type { get; set; } = AccountType.TypeToString(AccountType.Type.User);

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("partner")]
        public string Partner { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("org_info")]
        public string OrgInfo { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("silent_mode")]
        public bool SilentMode { get; set; } = true;

        [JsonProperty("billing_frequency")]
        public string BillingFrequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly);

        [JsonProperty("subscription")]
        public string Subscription { get; set; } = SubscriptionType.TypeToString(DataModel.Model.SubscriptionType.Type.Free);

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("referral_code")]
        public string ReferralCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("action_id")]
        public string ActionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_id")]
        public string EmailID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("referral_program_code")]
        public string ReferralProgramCode { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
