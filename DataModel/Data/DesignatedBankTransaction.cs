using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DesignatedBankTransaction
    {
        [JsonProperty("bank_transaction_id")]
        public string BankTransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        // a single transaction can have multiple transaction parts -- for example 2 store purchases associated to 2 diff campaigns
        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        // transaction date
        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // what was the transaction - donate, offer, event, store, raffle, or auction
        [JsonProperty("source")]
        public string Source { get; set; } = DefaultValue.EMPTY_STRING;

        // what is of the id for the transaction source
        [JsonProperty("source_id")]
        public string SourceID { get; set; } = DefaultValue.EMPTY_STRING;

        // what is of the id for the campaign
        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // what is the amount of the transaction
        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        // what is the amount of the transaction
        [JsonProperty("charged_amount")]
        public decimal ChargedAmount { get; set; } = 0;

        // did the payer cover fee
        [JsonProperty("payer_cover_amount")]
        public decimal PayerCoverAmount { get; set; } = 0;

        // what is the process fee of the transaction
        [JsonProperty("process_fee")]
        public decimal ProcessFee { get; set; } = 0;

        // what is the application fee of the transaction
        [JsonProperty("application_fee")]
        public decimal ApplicationFee { get; set; } = 0;

        // what is the transfer fee of the transaction
        [JsonProperty("transfer_fee")]
        public decimal TransferFee { get; set; } = 0;

        // the charge id -- origianl charge id
        [JsonProperty("charge_id")]
        public string ChargeID { get; set; } = DefaultValue.EMPTY_STRING;

        // the payout id
        [JsonProperty("payout_id")]
        public string PayoutID { get; set; } = DefaultValue.EMPTY_STRING;

        // the bank account id
        [JsonProperty("bank_account_id")]
        public string BankAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // the connected account id
        [JsonProperty("connected_account_id")]
        public string ConnectedAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // the account id 
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // transaction status 
        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Ready);

        // process timestamp
        [JsonProperty("process_timestamp")]
        public DateTime ProcessTimestamp { get; set; } = DefaultValue.UtcNow();

        // overall fee = process fee + transfer fee or if payer cover fee (>0) then just transfer fee
        [JsonProperty("overall_fee")]
        public decimal OverallFee { get; set; } = 0;

        // cost to the user for the transaction
        [JsonProperty("transaction_fee")]
        public decimal TransactionFee { get; set; } = 0;

        // Transfer amount = Amount - OverallFee
        [JsonProperty("transfer_amount")]
        public decimal TransferAmount { get; set; } = 0;
    }
}
