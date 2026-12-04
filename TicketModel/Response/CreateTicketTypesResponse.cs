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
    public class CreateTicketTypesResponse : LambdaResponse
    {
        [JsonProperty("sucess_ticket_type_ids")]
        public List<string> SuccessTicketTypeIDs { get; set; } = new List<string>();

        [JsonProperty("failed_ticket_types")]
        public List<TicketType> FailedTicketTypes { get; set; } = new List<TicketType>();
    }
}
