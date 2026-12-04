using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("DesignatedBankTransaction")]
    public class DesignatedBankTransactionDb
    {
        [PrimaryKey]
        public string BankTransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        // a single transaction can have multiple transaction parts -- for example 2 store purchases associated to 2 diff campaigns
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        // transaction date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // what was the transaction - donate, offer, event, store, raffle, or auction
        public string Source { get; set; } = DefaultValue.EMPTY_STRING;

        // what is of the id for the transaction source
        public string SourceID { get; set; } = DefaultValue.EMPTY_STRING;

        // what is of the id for the campaign
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // what is the amount of the transaction
        public decimal Amount { get; set; } = 0;

        // what is the total charged amount of the transaction
        public decimal ChargedAmount { get; set; } = 0;

        // fee for process the transaction
        public decimal ProcessFee { get; set; } = 0;

        // fee for process the transaction
        public decimal ApplicationFee { get; set; } = 0;

        // fee for transferring funds
        public decimal TransferFee { get; set; } = 0;

        // did the payer cover fee
        public decimal PayerCoverAmount { get; set; } = 0;

        // the charge id -- origianl charge id
        public string ChargeID { get; set; } = DefaultValue.EMPTY_STRING;

        // the payout id
        public string PayoutID { get; set; } = DefaultValue.EMPTY_STRING;

        // the bank account id
        public string BankAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // the connected account id
        public string ConnectedAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // the account id 
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // transaction status - switch to pending on transferring and set to complete on success
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Ready);

        // process timestamp - when the transaction was processed
        public DateTime ProcessTimestamp { get; set; } = DefaultValue.UtcNow();

        // overall fee = process fee + transfer fee or if payer cover fee (>0) then just trsnafer fee
        public decimal OverallFee { get; set; } = 0;

        // transaction fee = process fee + transfer fee or if payer cover fee (>0) then just trsanfer fee
        public decimal TransactionFee { get; set; } = 0;

        // Transfer amount = Amount - OverallFee
        public decimal TransferAmount { get; set; } = 0;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
