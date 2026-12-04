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
    public class UpdateSubscriptionPayload
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("new_subscription_info")]
        public SubscriptionInfo NewSubscriptionInfo { get; set; } = null;

        [JsonProperty("current_subscription_info")]
        public SubscriptionInfo CurrentSubscriptionInfo { get; set; } = null;

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
