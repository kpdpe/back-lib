using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Store.Model
{
    public class GetStoreFrontItemRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("storefront_id")]
        public string StoreFrontID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("storefront_item_id")]
        public string StoreFrontItemID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
