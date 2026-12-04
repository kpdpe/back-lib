using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("PaymentTransaction")]
    public class PaymentTransactionDb
    {
        [PrimaryKey]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        // type of transaction: subscription, dispute, payout
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        // type id of transaction: subscription, dispute, payout
        public string TransactionTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // type of entry: credit (inflow of fund) / debit  (outflow of fund)
        public string EntryType { get; set; } = DefaultValue.EMPTY_STRING;

        // date of the transaction
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // account of the payee
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // account of the payer
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // email of the payer
        public string PayerEmail { get; set; } = DefaultValue.EMPTY_STRING;

        // payment method
        public string PaymentMethod { get; set; } = PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard);

        // payment source: card id, bank id,... etc.
        public string PaymentSource { get; set; } = DefaultValue.EMPTY_STRING;

        // total amount
        public decimal TotalAmount { get; set; } = 0;

        // payment amount
        public decimal PaymentAmount { get; set; } = 0;

        // fee
        public decimal FeeAmount { get; set; } = 0;

        // type of fee
        public string FeeType { get; set; } = DefaultValue.EMPTY_STRING;

        // year-month - xxxx-xx: 2024-11 or 2024-08... support monthly statement
        public string YearMonth { get; set; } = DefaultValue.EMPTY_STRING;

        // year - xxxx: 2024, 2025, 2026... support yearly statement
        public string Year { get; set; } = DefaultValue.EMPTY_STRING;

        // environment
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // reference id
        public string ReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        // notes
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        // Status: credited, paid, redeemed, refunded, disputed, pending, failed, cancelled, expired, NA
        public string StatusState { get; set; } = TransactionStatus.StatusToString(TransactionStatus.Status.NA);

        // date of the last update
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        public string PaymentRecord { get; set; } = DefaultValue.EMPTY_STRING;

        // processor: stripe, paypal, square, adyen, braintree... etc.
        public string Processor { get; set; } = DefaultValue.EMPTY_STRING;

        public string ChargeID { get; set; } = DefaultValue.EMPTY_STRING;

        public string SettlementID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentIntentID { get; set; } = DefaultValue.EMPTY_STRING;

        public string RefundID { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal RefundAmount { get; set; }

        public string RefundStatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string RefundReason { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime? RefundRequestedDate { get; set; }

        public DateTime? RefundedDate { get; set; }

        public DateTime? CanceledDate { get; set; }

        public DateTime? CancelRequestedDate { get; set; }

        public string StatusReason { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
