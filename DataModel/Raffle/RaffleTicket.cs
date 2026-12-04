using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class RaffleTicket
    {
        [JsonProperty("raffle_ticket_id")]
        public string RaffleTicketID { get; set; } = DefaultValue.EMPTY_STRING;

        // unique ticket number 
        [JsonProperty("ticket_number")]
        public string TicketNumber { get; set; } = DefaultValue.EMPTY_STRING;

        // event id 
        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        // event id 
        [JsonProperty("prize_id")]
        public string PrizeID { get; set; } = DefaultValue.EMPTY_STRING;

        // order id 
        [JsonProperty("order_id")]
        public string OrderID { get; set; } = DefaultValue.EMPTY_STRING;

        // ticket price 
        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        // status of the ticket 
        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        [JsonProperty("purchase_date")]
        public DateTime PurchaseDate { get; set; } = DefaultValue.UtcNow();

        // buyer's contact info 
        // creation date
        [JsonProperty("contact_info")]
        public string ContactInfo { get; set; } = DefaultValue.EMPTY_STRING;


        [JsonProperty("promo_discount")]
        public DiscountCategoryItem? PromoDiscount { get; set; } = null;

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
