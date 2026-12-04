using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SubscriptionInfo
    {
        // start subscription date
        [JsonProperty("create_date")]
        public DateTime? CreateDate { get; set; } = DateTime.UtcNow;

        // when was the last subscription update -- how long did it take to update subscription
        [JsonProperty("last_update_date")]
        public DateTime? LastUpdate { get; set; } = DateTime.UtcNow;

        // subscription 
        [JsonProperty("subscription")]
        public string Subscription { get; set; } = SubscriptionType.TypeToString(SubscriptionType.Type.Start);

        // subscription 
        [JsonProperty("subscription_status")]
        public string SubscriptionStatus { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.New);

        [JsonProperty("billing_cycle")]
        public string BillingCycle { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly);

        // target subscription (the intended subscription) - failed due to no payment 
        [JsonProperty("target_subscription")]
        public string TargetSubscription { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("target_billing_cycle")]
        public string TargetBillingCycle { get; set; } = DefaultValue.EMPTY_STRING;

        // schedule payment id.
        [JsonProperty("billing_id")]
        public string BillingID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bypass_payment")]
        public bool BypassPayment { get; set; } = false;
    }
}
