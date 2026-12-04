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
    public class ProcessorSetupInfoRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_method")]
        //public string PaymentMethod { get; set; } = PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard);
        public string PaymentMethod { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
