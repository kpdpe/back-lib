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
    public class ProcessAddOnItemsRequest : LambdaRequest
    {
        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("addon_items")]
        public List<SubscriptionAddOnItem> AddOnItems { get; set; } = new List<SubscriptionAddOnItem>();

        [JsonProperty("process")]
        public bool Process { get; set; } = true;
    }
}
