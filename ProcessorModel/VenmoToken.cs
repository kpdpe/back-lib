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
    public class VenmoToken : BraintreeToken
    {
        [JsonProperty("username")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("userid")]
        public string UserID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token")]
        public string Token { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_method_nonce")]
        public string PaymentMethodNonce { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
