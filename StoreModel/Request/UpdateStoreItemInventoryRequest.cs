using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Store.Model
{
    public class UpdateStoreItemInventoryRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("storefront_item_id")]
        public string StoreFrontItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("inventory_field_items")]
        public List<StoreInventoryFieldItem> InventoryFieldItems { get; set; } = null;
    }
}
