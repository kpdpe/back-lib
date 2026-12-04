using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{ 

    public class EventSponsorTier
    {
        [JsonProperty("sponsorship_package_id")]
        public string SponsorshipPackageID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sponsorship_package_type")]
        public string SponsorshipPackageType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("icon_url")]
        public string IconUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("label")]
        public string Label { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("quantity_available")]
        public long QuantityAvailable { get; set; }

        [JsonProperty("included_admissions")]
        public long IncludedAdmissions { get; set; }

        [JsonProperty("display_order")]
        public int DisplayOrder { get; set; }

        [JsonProperty("benefits")]
        public List<string>? Benefits { get; set; }
            = new();
    }
}
