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
    public class UpdateTicketAttributeRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_attribute_id")]
        public string TicketAttributeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_attribute")]
        public TicketAttribute TicketAttribute { get; set; } = null;
    }
}
