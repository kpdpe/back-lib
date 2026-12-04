using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class Category
    {
        [JsonProperty("category_id")]
        public string CategoryID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("category_type")]
        public string CategoryType { get; set; } = PromoCodeCategory.CategoryToString(PromoCodeCategory.Category.Organization);
    }

    public class OrganizationCategory: Category
    {
        [JsonProperty("organization_id")]
        public string OraganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_category_id")]
        public string OraganizationCategoryID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
