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
    public class CreatePaymentIntentRequest : LambdaRequest
    {
        [JsonProperty("processor")]
        public string Processor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_method")]
        public string PaymentMethod { get; set; } = PaymentMethods.MethodToString(PaymentMethods.Method.Ach);

        [JsonProperty("amount")]
        public decimal Amount{ get; set; } = 0;

        [JsonProperty("currency")]
        public string Currency { get; set; } = CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("meta_data")]
        public Dictionary<string, string> MetaData { get; set; } = null;

    }
}
