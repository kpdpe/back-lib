using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    [Alias("TransactionAmount")]
    public class TransactionAmountDb
    {
        // Private donation answers: never project these into public giving records or donor profiles.
        public long AdditionalInformationRevision { get; set; }
        public string AdditionalInformationVersion { get; set; } = "";
        public List<DataFieldItem> AdditionalInformationAnswers { get; set; } = new();

        public decimal SmsDonationAmount { get; set; }
        public string SmsAccountScopeKey { get; set; } = " ";

        public string SocialAccountScopeKey { get; set; } = "";
        public string SocialPostID { get; set; } = DefaultValue.EMPTY_STRING;
        public string SmsMessageID { get; set; } = "";
        public decimal SocialDonationAmount { get; set; }

        [PrimaryKey]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        // transaction date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // what was the transaction - donate, offer, event, store, raffle, or auction
        public string Source { get; set; } = DefaultValue.EMPTY_STRING;

        public string SourceID { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal Amount { get; set; } = 0;

        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;
        public string PayerEmail { get; set; } = DefaultValue.EMPTY_STRING;

        public string SponsorAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;
        public string PayeeAccountName { get; set; } = DefaultValue.EMPTY_STRING;
        public string PayeeAccountType { get; set; } = DefaultValue.EMPTY_STRING;

        public string Campaign { get; set; } = DefaultValue.EMPTY_STRING;
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        public string CampaignType { get; set; } = DefaultValue.EMPTY_STRING;
        public string CampaignTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Location { get; set; } = DefaultValue.EMPTY_STRING;
        public string PayeeCity { get; set; } = DefaultValue.EMPTY_STRING;
        public string PayeeState { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransactionNumber { get; set; } = DefaultValue.EMPTY_STRING;

        public string XRefID { get; set; } = DefaultValue.EMPTY_STRING;

        public string GivingRecord { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // processor
        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        public string OnetimePayRequestJson { get; set; } = DefaultValue.EMPTY_STRING;
        public string PaymentJson { get; set; } = DefaultValue.EMPTY_STRING;
        public string TransactionDetailsJson { get; set; } = DefaultValue.EMPTY_STRING;

        // =========================================================
        // FUND TRANSFER / PAYOUT PIPELINE
        // =========================================================

        /// <summary>
        /// Indicates whether this transaction requires moving funds
        /// from platform → payee (PayPal, ACH, etc.)
        /// </summary>
        public bool RequiresExternalPayout { get; set; } = false;

        /// <summary>
        /// When processor indicates funds are captured
        /// </summary>
        public DateTime? SettledDate { get; set; } = null;

        /// <summary>
        /// When this transaction becomes eligible for payout
        /// </summary>
        public DateTime? PayoutDate { get; set; } = null;

        /// <summary>
        /// payout status:
        /// na → no payout required
        /// pending_settlement → waiting on processor confirmation
        /// scheduled → ready for payout job
        /// processing → picked up by payout job
        /// paid → transfer succeeded
        /// unpaid → failed, retryable
        /// blocked → cannot payout
        /// </summary>
        public string PayoutStatusState { get; set; } =
            StatusStateType.StatusToString(StatusStateType.Type.NA);

        public string PayoutResult { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        // =========================================================
        // PAYOUT CALCULATION
        // =========================================================

        public decimal GrossAmount { get; set; } = 0;

        public decimal ProcessorFeeAmount { get; set; } = 0;

        public decimal PlatformFeeAmount { get; set; } = 0;

        /// <summary>
        /// Final amount transferred to payee
        /// </summary>
        public decimal TransferAmount { get; set; } = 0;

        public string Currency { get; set; } = "usd";

        // =========================================================
        // STRIPE CONNECT TRANSFER
        // =========================================================

        public string StripeConnectedAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string StripeTransferID { get; set; } = DefaultValue.EMPTY_STRING;

        // =========================================================
        // JOB CONTROL (CRITICAL FOR SCALE + SAFETY)
        // =========================================================

        public int PayoutAttemptCount { get; set; } = 0;

        public string PayoutLeaseID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime? PayoutLeaseExpiresUtc { get; set; } = null;

        // =========================================================
        // INDEXING (NO SCANS)
        // =========================================================

        /// <summary>
        /// Example: prod#paypal#scheduled
        /// </summary>
        public string PayoutLookupKey { get; set; } = DefaultValue.EMPTY_STRING;

        /// <summary>
        /// Used as sort key for due processing
        /// </summary>
        public long PayoutDueEpochMs { get; set; } = 0;

        /// <summary>
        /// Example: prod#paypal#CAPTURE_ID
        /// </summary>
        public string ProcessorXRefKey { get; set; } = DefaultValue.EMPTY_STRING;

        // =========================================================
        // CHILD TRANSACTIONS
        // =========================================================

        public bool HasChildTransactions { get; set; } = false;

        public List<string> ChildTransactionIDs { get; set; } = new List<string>();
    }
}
