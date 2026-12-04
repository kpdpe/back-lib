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
    public class AddPaymentSourceResponse : LambdaResponse
    {
        [JsonProperty("processor")]
        public string Processor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_method")]
        public string PaymentMethod { get; set; } = PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard);

        [JsonProperty("payload")]
        public string Payload { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("new_client_secret")]
        public string NewClientSecret { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
