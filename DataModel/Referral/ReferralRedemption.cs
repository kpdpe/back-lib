using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System;

namespace ScanPay.DataModel.Model
{
    public class ReferralRedemption
    {
        //Identity

        [JsonProperty("redemption_id")]
        public string RedemptionID { get; set; } = string.Empty;

        [JsonProperty("runway")]
        public string Runway { get; set; } = string.Empty;

        //Relationships

        [JsonProperty("referrer_account_id")]
        public string ReferrerAccountID { get; set; } = string.Empty;

        [JsonProperty("referrer_account_name")]
        public string ReferrerAccountName { get; set; } = string.Empty;

        //Redemption Details

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; } = "USD";

        [JsonProperty("status")]
        public string Status { get; set; } = string.Empty;

        // payout metadata

        [JsonProperty("payment_processor")]
        public string PaymentProcessor { get; set; } = string.Empty;

        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = string.Empty;

        [JsonProperty("transfer_id")]
        public string TransferID { get; set; } = string.Empty;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = string.Empty;

        [JsonProperty("batch_id")]
        public string BatchID { get; set; } = string.Empty;

        //Dates

        [JsonProperty("request_date")]
        public DateTime RequestDate { get; set; }

        [JsonProperty("processing_date")]
        public DateTime? ProcessingDate { get; set; }

        [JsonProperty("paid_date")]
        public DateTime? PaidDate { get; set; }

        [JsonProperty("failed_date")]
        public DateTime? FailedDate { get; set; }

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; }

        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; }

        //Metadata

        [JsonProperty("notes")]
        public string Notes { get; set; } = string.Empty;

        [JsonProperty("failure_reason")]
        public string FailureReason { get; set; } = string.Empty;

        // ================================
        // Computed Properties
        // ================================

        [JsonIgnore]
        public bool IsRequested =>
            Status.Equals(
                ReferralRedemptionStatus.Requested,
                StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool IsProcessing =>
            Status.Equals(
                ReferralRedemptionStatus.Processing,
                StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool IsPaid =>
            Status.Equals(
                ReferralRedemptionStatus.Paid,
                StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool IsFailed =>
            Status.Equals(
                ReferralRedemptionStatus.Failed,
                StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool IsCanceled =>
            Status.Equals(
                ReferralRedemptionStatus.Canceled,
                StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public string DisplayAmount =>
            $"{Currency} {Amount:N2}";
    }
}