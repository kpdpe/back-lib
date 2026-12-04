using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Event.Model
{
    public class GetEventsRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // owner of the event
        [JsonProperty("event_type")]
        public string EventType { get; set; } = DefaultValue.EMPTY_STRING;

        // empty status -> returns all
        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("display_only")]
        public bool DisplayOnly { get; set; } = false;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("query")]
        public string Query { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("limit")]
        public int Limit { get; set; } = 50;

    }
}
