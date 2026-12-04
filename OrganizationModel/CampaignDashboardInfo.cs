using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.DataModel.Model.Data;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Organization.Model
{
    public class CampaignDashboardInfo
    {
        [JsonProperty("organization")]
        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_status")]
        public string OrganizationStatus { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("selected_campaign")]
        public CampaignInfo SelectedCampaign { get; set; } = null;

        [JsonProperty("open_campaigns")]
        public List<CampaignInfo> OpenCampaigns { get; set; } = null;

        [JsonProperty("bulletin_items")]
        public List<BulletinItem> BulletinItems { get; set; } = null;
    }
}
