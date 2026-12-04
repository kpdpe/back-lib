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
    public class TicketCheckoutRequest : LambdaRequest
    {
        [JsonProperty("sponsorship_checkout", NullValueHandling = NullValueHandling.Ignore)]
        public SponsorshipCheckoutRequest SponsorshipCheckout { get; set; }

        [JsonProperty("sponsorship_checkouts")]
        public List<SponsorshipCheckoutRequest> SponsorshipCheckouts { get; set; }

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("order_items")]
        public List<TicketOrderItem> Items { get; set; } = new List<TicketOrderItem>();

        [JsonProperty("applied_promo_codes")]
        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = new List<AppliedPromoCode>();

        [JsonProperty("email")]
        public string EMail { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("additional_info")]
        public List<DataFieldItem> AdditionalInfo { get; set; } = null;
    }
}
