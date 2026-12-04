using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Raffle.Model
{
    public class OrderResponse : LambdaResponse
    {
        [JsonProperty("sponsorship_purchase", NullValueHandling = NullValueHandling.Ignore)]
        public SponsorshipPurchaseSummary SponsorshipPurchase { get; set; }

        [JsonProperty("owner")]
        public string Owner { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_id")]
        public string OwnerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_email")]
        public string OwnerEmail { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("small_logo_path")]
        public string SmallLogoPath { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("intake_rules")]
        public IntakeRules IntakeRules { get; set; } = null;

        [JsonProperty("quantity")]
        public long NumberOfTickets { get; set; } = 0;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        // email of the buyer
        [JsonProperty("contact_info")]
        public ContactInfo ContactInfo { get; set; } = null;

        // accountid of the buyer
        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("order_id")]
        public string OrderID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_tickets")]
        public List<RaffleEventTicket> EventTickets { get; set; } = new List<RaffleEventTicket>();

        [JsonProperty("applied_promo_codes")]
        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = new List<AppliedPromoCode>();

        [JsonProperty("discount_amount")]
        public decimal DiscountAmount { get; set; } = 0;
    }
}
