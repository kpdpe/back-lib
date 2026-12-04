using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.Payment.Model
{
    public class SchedulePaymentRequest : LambdaRequest
    {
        [JsonProperty("target_source_id")]
        public string TargetSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("frequency")]
        public string Frequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly);

        [JsonProperty("start_date")]
        public DateTime StartDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("end_date")]
        public DateTime EndDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_type")]
        public string PaymentTransactionType { get; set; } = TransactionType.TypeToString(TransactionType.Type.Donate);

        [JsonProperty("payment_info")]
        public PaymentInfo PaymentInfo { get; set; } = null;
    }
}
