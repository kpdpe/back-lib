using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Processor.Model
{
    public class PayPalToken: BraintreeToken
    {
        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_id")]
        public string PayerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_method_nonce")]
        public string PaymentMethodNonce { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token")]
        public string Token { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
