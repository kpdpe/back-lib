using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ReferralCommission
    {
        // Identity
        [JsonProperty("commission_id")]
        public string CommissionID { get; set; } = string.Empty;

        // account of the referrer
        [JsonProperty("referrer_account_id")]
        public string ReferrerAccountID { get; set; } = string.Empty;

        // the account that is being referred - nonprofit organization
        [JsonProperty("referee_account_id")]
        public string RefereeAccountID { get; set; } = string.Empty;


        // the account that is being referred - nonprofit organization name
        [JsonProperty("referee_account_name")]
        public string RefereeAccountName { get; set; } = string.Empty;

        // id of the referral program that generated this commission
        [JsonProperty("program_id")]
        public string ProgramID { get; set; } = string.Empty;

        // name of the referral program that generated this commission
        [JsonProperty("program_name")]
        public string ProgramName { get; set; } = string.Empty;

        // the referral program code that generated this commission
        [JsonProperty("program_code")]
        public string ProgramCode { get; set; } = string.Empty;

        // Source Transaction
        [JsonProperty("source_transaction_id")]
        public string SourceTransactionID { get; set; } = string.Empty;

        // the transaction number from the source system -- human readable identifier for the transaction that generated this commission
        [JsonProperty("source_transaction_number")]
        public string SourceTransactionNumer { get; set; } = string.Empty;

        [JsonProperty("source_transaction_type")]
        public string SourceTransactionType { get; set; } = string.Empty;

        [JsonProperty("source_transaction_type_id")]
        public string SourceTransactionTypeID { get; set; } = string.Empty;

        // Commission Details
        [JsonProperty("commission_type")]
        public string CommissionType { get; set; } = string.Empty;

        [JsonProperty("status")]
        public string Status { get; set; } = string.Empty;

        [JsonProperty("commission_amount")]
        public decimal CommissionAmount { get; set; }

        [JsonProperty("base_amount")]
        public decimal BaseAmount { get; set; }

        [JsonProperty("commission_rate")]
        public decimal CommissionRate { get; set; }

        [JsonProperty("platform_fee_amount")]
        public decimal PlatformFeeAmount { get; set; }

        [JsonProperty("gross_transaction_amount")]
        public decimal GrossTransactionAmount { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; } = "USD";

        // Lifecycle Dates
        [JsonProperty("earned_date")]
        public DateTime EarnedDate { get; set; }

        [JsonProperty("available_date")]
        public DateTime? AvailableDate { get; set; }

        [JsonProperty("paid_date")]
        public DateTime? PaidDate { get; set; }

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; }

        [JsonProperty("last_update_date")]
        public DateTime LastUpdateDate { get; set; }

        // Reversal / Adjustment
        [JsonProperty("reversal_of_commission_id")]
        public string ReversalOfCommissionID { get; set; } = string.Empty;

        // Payout Tracking
        [JsonProperty("payout_batch_id")]
        public string PayoutBatchID { get; set; } = string.Empty;

        [JsonProperty("payout_transaction_id")]
        public string PayoutTransactionID { get; set; } = string.Empty;

        // Metadata
        [JsonProperty("notes")]
        public string Notes { get; set; } = string.Empty;

        // ================================
        // Computed Properties (ignored in JSON)
        // ================================

        [JsonIgnore]
        public bool IsPending =>
            Status.Equals(ReferralCommissionStatus.Pending, StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool IsApproved =>
            Status.Equals(ReferralCommissionStatus.Approved, StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool IsPayable =>
            Status.Equals(ReferralCommissionStatus.Payable, StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool IsPaid =>
            Status.Equals(ReferralCommissionStatus.Paid, StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool IsReversed =>
            Status.Equals(ReferralCommissionStatus.Reversed, StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool IsNegative =>
            CommissionAmount < 0;

        [JsonIgnore]
        public string DisplayAmount =>
            $"{Currency} {CommissionAmount:N2}";
    }
}
