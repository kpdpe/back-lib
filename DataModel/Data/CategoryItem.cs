using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CategoryItem
    {
        [JsonProperty("category_id")]
        public string CategoryID { get; set; } = DefaultValue.EMPTY_STRING;

        // sub category ids: ticket type id or store item id
        [JsonProperty("sub_category_id")]
        public string SubCategoryID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 1;
    }
}
