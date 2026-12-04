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
    public class GetStoreItemInventoryResponse : LambdaResponse
    {
        [JsonProperty("store_front_item_id")]
        public string StoreFrontItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("number_on_hand")]
        public long NumberOnHand { get; set; } = 0;

        [JsonProperty("inventory_field_items")]
        public List<StoreInventoryFieldItem> InventoryFieldItems { get; set; } = null;
    }
}
