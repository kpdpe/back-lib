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
    public class SetupInfoPayload
    {
        // customer id for the processor
        [JsonProperty("customer_id")]
        public string CustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        // payment setup intent - card  
        [JsonProperty("card_setup_intent")]
        public string CardSetupIntent { get; set; } = DefaultValue.EMPTY_STRING;

        // payment setup intent - bank account (ach)  
        [JsonProperty("bank_setup_intent")]
        public string BankSetupIntent { get; set; } = DefaultValue.EMPTY_STRING;
    }
    
    public class StripeSetupInfoPayload
    {
        // customer id for the processor
        [JsonProperty("customer_id")]
        public string CustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card_client_secret")]
        public string CardClientSecret { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_client_secret")]
        public string BankClientSecret { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class ProcessorSetupInfoResponse : LambdaResponse
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processor")]
        public string Processor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payload")]
        public string Payload { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
