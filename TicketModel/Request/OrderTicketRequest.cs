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
    public class OrderTicket
    {
        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_type_id")]
        public string TicketTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 0;
    }

    public class OrderTicketRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("order_tickets")]
        public List<OrderTicket> OrderTickets{ get; set; } = new List<OrderTicket>();

        [JsonProperty("applied_promo_codes")]
        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = new List<AppliedPromoCode>();

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("additional_info")]
        public List<DataFieldItem> AdditionalInfo { get; set; } = null;
    }
}
