using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PurchasedTicket
    {
        [JsonProperty("ticket_id")]
        public string TicketID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_event")]
        public string TicketEvent { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_type")]
        public string TicketType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("price_category")]
        public string PriceCategory { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("pdf_url")]
        public string PDFUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_status")]
        public string TicketStatus { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Paid);

        [JsonProperty("number_of")]
        public long NumberOf { get; set; } = 1;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 1;
    }
}
