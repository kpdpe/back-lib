using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SubscriptionDetails
    {
        [JsonProperty("monthly_price")]
        public decimal MonthlyPrice { get; set; } = 0;

        [JsonProperty("contact_allowance")]
        public long ContactAllowance { get; set; } = 0;

        [JsonProperty("email_allowance")]
        public long EmailAllowance { get; set; } = 0;

        [JsonProperty("sms_credits_allowance")]
        public long SMSCreditsAllowance { get; set; } = 0;

        [JsonProperty("standard_platform_fee")]
        public decimal StandardPlatformFee { get; set; } = 0;

        [JsonProperty("premium_platform_fee")]
        public decimal PremiumPlatformFee { get; set; } = 0;

        [JsonProperty("capacity_addons")]
        public  List<AddOnMenuItem> CapacityAddOns{ get; set; } = new List<AddOnMenuItem>();

        [JsonProperty("channel_addons")]
        public List<AddOnMenuItem> ChannelAddOns { get; set; } = new List<AddOnMenuItem>();

        [JsonProperty("premium_addons")]
        public List<AddOnMenuItem> PremiumAddOns { get; set; } = new List<AddOnMenuItem>();

        [JsonProperty("subscription_addons")]
        public List<SubscriptionAddOnItem> SubscriptionAddOnItems { get; set; } = new List<SubscriptionAddOnItem>();


    }
}
