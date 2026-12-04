using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Payment.Model
{
    public class PaymentTransactionRecord
    {
        [JsonProperty("status")]
        public string Status { get; set; } = "";

        [JsonProperty("details")]
        public string Details { get; set; } = "";

        [JsonProperty("charge_id")]
        public string ChargeID { get; set; } = "";

        [JsonProperty("settlement_id")]
        public string SettlementID { get; set; } = "";

        [JsonProperty("customer_id")]
        public string CustomerID { get; set; } = "";

        [JsonProperty("token")]
        public string Token { get; set; } = "";

        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = "";

        // PayPal
        [JsonProperty("payer_id")]
        public string PayerID { get; set; } = "";

        [JsonProperty("email")]
        public string Email { get; set; } = "";

        // Venmo
        [JsonProperty("user_id")]
        public string UserID { get; set; } = "";

        [JsonProperty("username")]
        public string Username { get; set; } = "";

    }
}
