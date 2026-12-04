using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.Ticket.Model
{
    public class OrderTicketResponse:LambdaResponse
    {
        [JsonProperty("tickets")]
        public List<EventTicket> Tickets { get; set; } = null;

        [JsonProperty("number_of_ticket")]
        public long NumberOfTickets { get; set; } = 0;

        [JsonProperty("amount_paid")]
        public decimal AmountPaid { get; set; } = 0;

        // email of the buyer
        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        // accountid of the buyer
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
