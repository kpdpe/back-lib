using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DiscountCategoryItem
    {
        [JsonProperty("category_id")]
        public string CategoryID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sub_category_id")]
        public string SubCategoryID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("price")]
        public decimal Price{ get; set; } = 0;

        [JsonProperty("discount_price")]
        public decimal DiscountPrice { get; set; } = 0;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 1;

        [JsonProperty("discount_amount")]
        public decimal DiscountAmount { get; set; } = 0;
    }
}
