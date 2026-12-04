using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Payment.Model
{
    public class ProcessSchedulePayRequest: LambdaRequest
    {
        [JsonProperty("schedule_payment_transaction_id")]
        public string SchedulePaymentTransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processing_lease_id")]
        public string ProcessingLeaseID { get; set; } = DefaultValue.EMPTY_STRING;

        // optional hydrated fields for in-memory use
        [JsonProperty("schedule_payment_id")]
        public string SchedulePaymentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("idempotency_key")]
        public string IdempotencyKey { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("due_date")]
        public string DueDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_link")]
        public bool EmailLink { get; set; } = false;

        [JsonProperty("payer_cover_fees")]
        public bool PayerCoverFees { get; set; } = false;

        [JsonProperty("payer_cover_amount")]
        public decimal PayerCoverAmount { get; set; } = 0;

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_account_id")]
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("target_source_id")]
        public string TargetSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("target_source_name")]
        public string TargetSourceName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("target_source_type")]
        public string TargetSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("schedule_type")]
        public string ScheduleType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_type")]
        public string PaymentSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_name")]
        public string PaymentSourceName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; }

        [JsonProperty("process_mode")]
        public SchedulePaymentProcessMode ProcessMode { get; set; } =
            SchedulePaymentProcessMode.Auto;

        [JsonProperty("force_release_lease")]
        public bool ForceReleaseLease { get; set; } = false;
    }
}
