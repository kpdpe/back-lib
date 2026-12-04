using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TransactionAmount
    {
        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // what was the transaction - donate, offer, event, store, raffle, or auction
        [JsonProperty("source")]
        public string Source { get; set; } = DefaultValue.EMPTY_STRING;

        // what is of the id for the transaction source
        [JsonProperty("source_id")]
        public string SourceID { get; set; } = DefaultValue.EMPTY_STRING;

        // what is the amount of the transaction
        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        // who was the payer - does the payer exist in the platform.  If account id is empty, payer is not in the platform. 
        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // email for the payer
        [JsonProperty("payer_email")]
        public string PayerEmail { get; set; } = DefaultValue.EMPTY_STRING;

        // is there a sponsor for the transaction
        [JsonProperty("sponsor_account_id")]
        public string SponsorAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // giving record - for donations, this is the designation or fund
        [JsonProperty("giving_record")]
        public string GivingRecord { get; set; } = DefaultValue.EMPTY_STRING;

        // transaction number - unique number for the transaction
        [JsonProperty("transaction_number")]
        public string TransactionNumber { get; set; } = DefaultValue.EMPTY_STRING;

        // organization id
        [JsonProperty("payee_account_id")]
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization name
        [JsonProperty("payee_account_name")]
        public string PayeeAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign name
        [JsonProperty("campaign_name")]
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign name
        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // processor 
        [JsonProperty("processor")]
        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        // transfer status - for non stripe processors, we will need to transfer the transaction amount to the payee after funds is received by the platform
        // if transafer is required, this field will be set to pending and updated to completed when transfer is complete
        [JsonProperty("transfer_status")]
        public string TransferStatusState { get; set; } = DefaultValue.EMPTY_STRING;

        // transfer timestamp
        [JsonProperty("transfer_datetime")]
        public DateTime? TransferDateTime { get; set; } = null;

        // persist this to support onetime pay requests that need to be confirmed in the frontend
        [JsonProperty("onetime_pay_request")]
        public string OnetimePayRequest { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
