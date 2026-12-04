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
    public class SubscriptionPayload
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("billing_cycle")]
        public string BillingCycle { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly);

        [JsonProperty("subscription")]
        public string Subscription { get; set; } = SubscriptionType.TypeToString(SubscriptionType.Type.Free);

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("referrer_code")]
        public string ReferrerCode { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
