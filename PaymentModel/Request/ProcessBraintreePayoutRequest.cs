using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Payment.Model
{
    public class ProcessBraintreePayoutRequest: LambdaRequest
    {
        // campaign_id 
        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
