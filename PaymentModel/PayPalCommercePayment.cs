using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Payment.Model
{
    public class PayPalCommercePayment
    {
        // order_id in PayPal Commerce is the id in PayPal REST API
        [JsonProperty("order_id")]
        public string OrderID { get; set; } = DefaultValue.EMPTY_STRING;

        // customer_id in PayPal Commerce is the payer_id in PayPal REST API
        [JsonProperty("payer_id")]
        public string PayerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_id")]
        public string PaymentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source")]
        public string PaymentSource { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
