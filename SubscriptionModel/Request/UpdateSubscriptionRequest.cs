using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Subscription.Model
{
    public class UpdateSubscriptionRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("subscription_info")]
        public SubscriptionInfo SubscriptionInfo { get; set; } = null;

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
