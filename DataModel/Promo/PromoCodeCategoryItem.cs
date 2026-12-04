using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class PromoCodeCategoryItem
    {
        [JsonProperty("category_id")]
        public string CategoryID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("category_name")]
        public string CategoryName { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
