using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class IndividualDashboardInfo
    {
        // individual account ID or email (external donor)
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("my_story")]
        public string MyStory { get; set; } = DefaultValue.EMPTY_STRING;

        // code for tiny_url to the sponsor page
        [JsonProperty("short_code")]
        public string ShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sponsor_items")]
        public List<SpotlightItem> SponsorShips { get; set; } = new List<SpotlightItem>();
    }
}
