using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class StoreFrontItemAttribute
    {
        [JsonProperty("storefront_item_attribute_id")]
        public string StoreFrontItemAttributeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("default")]
        public bool Default { get; set; } = false;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Descrtiption { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fields")]
        public List<StoreFrontItemAttributeField> Fields { get; set; } = new List<StoreFrontItemAttributeField>();
    }
}
