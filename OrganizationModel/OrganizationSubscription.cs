using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Organization.Model
{
    public class OrganizationSubscription
    {
        [JsonProperty("current_subscription_info")]
        public SubscriptionInfo SubscriptionInfo { get; set; } = new SubscriptionInfo();

        [JsonProperty("due_date")]
        public string DueDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("default_payment_source")]
        public WalletPaymentSource DefaultPaymentSource { get; set; } = null;

        [JsonProperty("available_subscriptions")]
        public Dictionary<string, DataModel.Model.Subscription> Subscriptions { get; set; } = new Dictionary<string, DataModel.Model.Subscription>();

        [JsonProperty("subscription_details")]
        public SubscriptionDetails SubscriptionDetails { get; set; } = null;
    }
}
