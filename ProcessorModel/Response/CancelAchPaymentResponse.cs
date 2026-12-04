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
    public class CancelAchPaymentResponse : LambdaResponse
    {
        [JsonProperty("payment_intent_id")]
        public string PaymentIntentID { get; set; } = "";

        [JsonProperty("previos_status")]
        public string PreviousStatus { get; set; } = "";

        [JsonProperty("current_status")]
        public string CurrentStatus { get; set; } = "";

        [JsonProperty("canceled")]
        public bool Canceled { get; set; } = false;

        [JsonProperty("cancel_requested")]
        public bool CancelRequested { get; set; } = false;
        
        [JsonProperty("processor")]
        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

    }
}
