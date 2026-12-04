using Newtonsoft.Json;
using ScanPay.DataModel.Model;

namespace ScanPay.Organization.Model
{
    public class ProcessingFee
    {
        [JsonProperty("base_plus_percent_amount")]
        public decimal BasePlusPercentAmount { get; set; } = 0;

        [JsonProperty("base_plus_per_transaction")]
        public decimal BasePlusPerTransaction { get; set; } = 0;
    }

    public class PaymentProcessingFee
    {
        [JsonProperty("payment_method")]
        public PaymentMethods.Method Method { get; set; } = PaymentMethods.Method.NA;
    }

    public class TransferProcessingFee
    {
#if false
        [JsonProperty("transfer_method")]
        public TransferMethods.Method Method { get; set; } = TransferMethods.Method.NA;
#endif
    }
}
