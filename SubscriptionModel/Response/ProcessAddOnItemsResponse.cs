using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Subscription.Model
{
    public class ProcessAddOnItemsResponse : LambdaResponse
    {
        // Items to be canceled from subscription - this could simply be a deduction of quantity or complete removal of the add-on item
        [JsonProperty("cancel_addon_items")]
        public List<SubscriptionAddOnItem> CancelItems{ get; set; } = new List<SubscriptionAddOnItem>();

        // Items to be added to subscription - this could simply be an addition of quantity
        [JsonProperty("add_addon_items")]
        public List<SubscriptionAddOnItem> AddItems { get; set; } = new List<SubscriptionAddOnItem>();
    }
}
