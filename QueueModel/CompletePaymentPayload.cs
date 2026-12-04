using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public class CompletePaymentPayloadData
    {
        [JsonProperty("transaction_details")]
        public TransactionDetails Details { get; set; } = null;

        [JsonProperty("payment")]
        public string PaymentJson { get; set; } = "";

        [JsonProperty("payee_account_id")]
        public string PayeeAccountID { get; set; } = "";

        [JsonProperty("payee_wallet_id")]
        public string PayeeWalletID { get; set; } = "";

        [JsonProperty("payee_name")]
        public string PayeeName { get; set; } = "";

        [JsonProperty("payee_account_type")]
        public string PayeeAccountType { get; set; } = "";

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = "";

        [JsonProperty("payer_wallet_id")]
        public string PayerWalletID { get; set; } = "";

        [JsonProperty("payer_name")]
        public string PayerName { get; set; } = "";

        [JsonProperty("payer_account_type")]
        public string PayerAccountType { get; set; } = "";

        [JsonProperty("sponsor_username")]
        public string SponsorUsername { get; set; } = "";
    }
}
