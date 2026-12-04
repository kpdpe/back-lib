using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TicketOrderItem
    {
        [JsonProperty("ticket_order_item_id")]
        public string TicketOrderItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_type_id")]
        public string TicketTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("admissions_per_ticket")]
        public int AdmissionsPerTicket { get; set; } = 1;

        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 0;

        [JsonProperty("price_category")]
        public TicketPriceCategory? PriceCategory { get; set; } = null;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tickets")]
        public Dictionary<long, EventTicket> EventTickets { get; set; } = new Dictionary<long, EventTicket>();

        [JsonProperty("promo_discount")]
        public DiscountCategoryItem? PromoDiscount { get; set; } = null;

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("additional_info")]
        public List<DataFieldItem> AdditionalInfo { get; set; } = new();
    }

    public class PurchasedTicketItem
    {
        [JsonProperty("ticket_order_item_id")]
        public string TicketOrderItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_type_id")]
        public string TicketTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_type")]
        public TicketType? TicketType { get; set; } = null;

        [JsonProperty("ticket_event")]
        public Event? TicketEvent { get; set; } = null;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 0;

        [JsonProperty("admissions_per_ticket")]
        public int AdmissionsPerTicket { get; set; } = 1;

        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        [JsonProperty("price_category")]
        public TicketPriceCategory? PriceCategory { get; set; } = null;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tickets")]
        public Dictionary<long, EventTicket> EventTickets { get; set; } = new Dictionary<long, EventTicket>();

        [JsonProperty("promo_discount")]
        public DiscountCategoryItem? PromoDiscount { get; set; } = null;

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("additional_info")]
        public List<DataFieldItem> AdditionalInfo { get; set; } = new();
    }
}
