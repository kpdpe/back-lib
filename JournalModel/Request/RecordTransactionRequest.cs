using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Journal.Model
{
    public class RecordTransactionRequest : LambdaRequest
    {
        // payer id
        [JsonProperty("payer_id")]
        public string PayerAccountID { get; set; } = AppConfigSettings.MASTER_ACCOUNT_ID;

        // payer email
        [JsonProperty("payer_email")]
        public string PayerEmail { get; set; } = DefaultValue.EMPTY_STRING;

        // payee id
        [JsonProperty("payee_id")]
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // id of the transaction
        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        // id of the transaction type
        [JsonProperty("transaction_type_id")]
        public string TransactionTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // source type: subscription payment, referral payout via redeemed, dispute_charge 
        [JsonProperty("transaction_type")]
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        // payment method: card / bank account
        [JsonProperty("payment_method")]
        public string PaymentMethod { get; set; } = DefaultValue.EMPTY_STRING;

        // payment source
        [JsonProperty("payment_source")]
        public string PaymentSource { get; set; } = DefaultValue.EMPTY_STRING;

        // reference id
        [JsonProperty("reference_id")]
        public string ReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        // description for transaction
        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        // amount for the transaction
        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        // amount of fee
        [JsonProperty("fee_amount")]
        public decimal FeeAmount { get; set; } = 0;

        // type of fee 
        [JsonProperty("fee_type")]
        public string FeeType { get; set; } = DataModel.Model.FeeType.TypeToString(DataModel.Model.FeeType.Type.BankFee);

        // entry type: credit or debit 
        [JsonProperty("entry_type")]
        public string EntryType { get; set; } = DataModel.Model.EntryType.TypeToString(DataModel.Model.EntryType.Type.Credit);

        // status: paid, credit, disputed 
        [JsonProperty("status")]
        public string Status { get; set; } = TransactionStatus.StatusToString(TransactionStatus.Status.NA);

        [JsonProperty("payment_record")]
        public string PaymentRecord { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
