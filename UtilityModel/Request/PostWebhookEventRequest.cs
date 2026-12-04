using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class ChargebackDetail
    {
        [JsonProperty("original_transaction_id")]
        public string OriginalTransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("reason")]
        public string Reason { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("summary")]
        public string Summary { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class PaymentDetail
    {
        [JsonProperty("amount_paid")]
        public decimal AmountPaid { get; set; } = 0;

        [JsonProperty("tax_amount")]
        public decimal TaxAmount { get; set; } = 0;

        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; } = 0;

        [JsonProperty("payer_cover_amount")]
        public decimal PayerCoverAmount { get; set; } = 0;

        [JsonProperty("fee_amount")]
        public decimal FeeAmount { get; set; } = 0;

        // Credit Card, ACH, Cash
        [JsonProperty("payment_method")]
        public string PaymentMethod { get; set; } = DefaultValue.EMPTY_STRING;

        // Redacted account used
        [JsonProperty("redacted_account_number")]
        public string RedactedAccountNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("credit_card_brand")]
        public string CreditCardBrand { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("currency_code")]
        public string CurrencyCode { get; set; } = DefaultValue.EMPTY_STRING;

    }

    public class PostWebhookEventRequest : LambdaRequest
    {
        [JsonProperty("payer_id")]
        public string PayerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_id")]
        public string PayeeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fund_account_name")]
        public string FundAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_type")]
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_date")]
        public DateTime TransactionDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("x_reference_id")]
        public string ExternalReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_detail")]
        public PaymentDetail PaymentDetail { get; set; } = new PaymentDetail();

        [JsonProperty("chargeback_detail")]
        public ChargebackDetail ChargebackDetail { get; set; } = new ChargebackDetail();
    }
}
