using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Account.Model
{
    public class GetSponsoredCampaignsDashboardInfoResponse
    {
        [JsonProperty("individual_id")]
        public string IndividualID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_url")]
        public string image_url { get; set; } = S3FileLocation.DEFAULT_SPONSOR_IMAGE;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sponsored_campaigns")]
        public List<SponsoredCampaign> SponsoredCampaigns { get; set; } = new List<SponsoredCampaign>();
    }
}
