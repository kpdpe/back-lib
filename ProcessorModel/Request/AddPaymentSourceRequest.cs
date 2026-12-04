using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Processor.Model
{
    public class AddPaymentSourceRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("wallet_id")]
        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_method")]
        public string PaymentMethod { get; set; } = PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard);

        [JsonProperty("processor")]
        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        [JsonProperty("payload")]
        public string Payload { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("nick_name")]
        public string NickName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("signup")]
        public bool Signup { get; set; } = false;
    }
}
