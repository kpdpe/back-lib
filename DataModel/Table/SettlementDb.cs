using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("Settlement")]
    public class SettlementDb
    {
        [PrimaryKey]
        // transaction id  
        public string SettlementID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        // date of transaction
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // processor payment id
        public string PaymentIntentID { get; set; } = DefaultValue.EMPTY_STRING;

        // charge id
        public string ChargeID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayeeName { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayerEmail { get; set; } = DefaultValue.EMPTY_STRING;

        // donation amount
        public decimal Amount { get; set; } = 0;

        // charge amount = amount + payer cover amount (0 or application fee amount) + tip amount.  
        public decimal ChargeAmount { get; set; } = 0;

        // payer cover amount (0 or application fee amount)
        public decimal PayerCoverAmount { get; set; }

        // Tip amount 
        public decimal TipAmount { get; set; }

        public string StatusState { get; set; } = TransactionStatus.StatusToString(TransactionStatus.Status.Charged);

        public DateTime? DisputeCreatedDate { get; set; } = null;

        public DateTime? DisputeClosedDate { get; set; } = null;

        public string DisputeID { get; set; } = DefaultValue.EMPTY_STRING;

        public string DisputeStatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string DisputeReason { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Dev);

        public string AppName { get; set; } = AppNames.NameToString(AppNames.Name.GiveAnywhere);

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        public bool DisputeAmountRecouped { get; set; }
        public bool DisputeFeeCharged { get; set; }
        public bool DisputeReserveReleased { get; set; }
        public decimal DisputeReserveAmount { get; set; }
        public decimal DisputeFeeAmount { get; set; }

        public DateTime? DisputeResolvedDate { get; set; }

        public bool DisputeContestFeeCharged { get; set; }
        public bool DisputeContested { get; set; }
        public decimal DisputeContestFeeAmount { get; set; }

        public bool DisputeAccepted { get; set; }

        // Refund

        public string RefundID { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal RefundAmount { get; set; }

        public string RefundStatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string RefundReason { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime? RefundRequestedDate { get; set; }

        public DateTime? RefundedDate { get; set; }

        public string RefundedByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransferID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransferReversalID { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
