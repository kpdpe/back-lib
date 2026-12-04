using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Ticket.Model
{
    public class GetOrderTicketsRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("order_tickets")]
        public List<OrderTicket> OrderTickets { get; set; } = new List<OrderTicket>();
    }
}
