using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Ticket.Model
{
    public class TrackTicketEventInventoryDetails
    {
        [JsonProperty("oragnization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("oragnization_name")]
        public string OrganizationName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; } = 0;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_ticketorder_infos")]
        public Dictionary<string, CampaignTicketOrderInfo>CampaignOrderInfos { get; set; } = new Dictionary<string, CampaignTicketOrderInfo>();
    }
}
