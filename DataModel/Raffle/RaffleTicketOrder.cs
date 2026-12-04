using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class RaffleTicketOrder
    {
        [JsonProperty("additional_info")]
        public List<DataFieldItem> AdditionalInfo { get; set; } = new();

        [JsonProperty("ticket_order_id")]
        public string TicketOrderID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_order_number")]
        public string TicketOrderNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_account_id")]
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; } = 0;

        [JsonProperty("tax_amount")]
        public decimal TaxAmount { get; set; } = 0;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("xreference_id")]
        public string xReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("date")]
        public DateTime Date { get; set; } = DateTime.UtcNow;

        [JsonProperty("order_number")]
        public string OrderNumber { get; set; } = DefaultValue.EMPTY_STRING;

        // payer contact info
        [JsonProperty("contact_info")]
        public ContactInfo? ContactInfo { get; set; } = null;

        // # of tickets
        [JsonProperty("number_tickets")]
        public long NumberOfTickets { get; set; } = 0;

        [JsonProperty("event_tickets")]
        public List<RaffleEventTicket> EventTickets { get; set; } = new List<RaffleEventTicket>();

        [JsonProperty("applied_promo_codes")]
        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = new List<AppliedPromoCode>();

        [JsonProperty("discount_amount")]
        public decimal DiscountAmount { get; set; } = 0;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sponsorship_purchase")]
        public SponsorshipPurchaseSummary? SponsorshipPurchase { get; set; }
    }
}
