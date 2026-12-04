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
    public class UpdateSubscriptionAddOnItemRequest : LambdaRequest
    {
        // id of the nonprofit
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("item_id")]
        public string ItemID { get; set; } = null;

        [JsonProperty("item")]
        public SubscriptionAddOnItem Item { get; set; } = null;
    }
}
