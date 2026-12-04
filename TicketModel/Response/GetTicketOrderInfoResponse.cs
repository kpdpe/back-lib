using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.Ticket.Model
{
    public class GetTicketOrderInfoResponse:LambdaResponse
    {
        [JsonProperty("owner")]
        public string Owner { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_id")]
        public string OwnerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_email")]
        public string OwnerEmail { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("small_logo_path")]
        public string SmallLogoPath { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("intake_rules")]
        public IntakeRules IntakeRules { get; set; } = null;

        [JsonProperty("order")]
        public TicketOrder Order { get; set; } = null;

        [JsonProperty("purchased_items")]
        public List<PurchasedTicketItem> Items { get; set; } = new List<PurchasedTicketItem>();
    }
}
