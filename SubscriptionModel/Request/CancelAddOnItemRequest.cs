using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Subscription.Model
{
    public class CancelAddOnItemRequest : LambdaRequest
    {
        // which account
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("addon_item_id")]
        public string AddOnItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("addon_item_ids")]
        public List<string> AddOnItemIDs { get; set; } = null;
    }
}
