using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Ticket.Model
{
    public class GetTicketInfoRequest : LambdaRequest
    {
        // format: {TicketOrderItemID}_{NumberOf}
        [JsonProperty("ticket_id")]
        public string TicketID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
