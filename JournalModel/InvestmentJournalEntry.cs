using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Journal.Model
{
    public class InvestmentJournalEntry
    {
        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // unique id of the user -- customer or partner
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // unique id of the user -- customer or partner
        [JsonProperty("account_name")]
        public string AccountName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country")]
        public string Country { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country_code")]
        public string CountryCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("investment_id")]
        public string InvestmentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("investment_type")]
        public string InvestmentType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("wallet_id")]
        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("crypto_wallet_id")]
        public string CryptoWalletID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("coinpocket_id")]
        public string CoinpocketID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("funding_id")]
        public string FundingID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("entry_type")]
        public string EntryType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("x_reference_id")]
        public string xReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fund_type")]
        public string FundType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fund_token")]
        public string FundToken { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fund_type_id")]
        public string FundTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("currency_code")]
        public string CurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("exchange_partner")]
        public string ExchangePartner { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("exchange_date")]
        public DateTime ExchangeDate { get; set; } = DateTime.MinValue;

        [JsonProperty("exchange_status_state")]
        public string ExchangeStatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("settlement_status_state")]
        public string SettlementStatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("settlement_date")]
        public DateTime SettlementDate { get; set; } = DateTime.MinValue;

        [JsonProperty("coin_receive_address")]
        public string CoinReceiveAddress { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("partner_account_id")]
        public string PartnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("partner_wallet_id")]
        public string PartnerWalletID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("partner_cryptowallet_id")]
        public string PartnerCryptoWalletID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("partner_coinpocket_id")]
        public string PartnerCoinpocketID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("partner_coin_receive_address")]
        public string PartnerCoinReceiveAddress { get; set; } = DefaultValue.EMPTY_STRING;

        // ID of fee journal
        [JsonProperty("fee_journal_id")]
        public string FeeJournalID { get; set; } = DefaultValue.EMPTY_STRING;

        // ID of settlement journalID
        [JsonProperty("settlement_journal_id")]
        public string SettlementJournalID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("coin_exchanged_details")]
        public string CoinExchangedDetails { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("coin_exchanged_amount")]
        public decimal CoinExchangedAmount { get; set; } = 0;

        [JsonProperty("coin_exchanged_fee")]
        public decimal CoinExchangedFee { get; set; } = 0;

        [JsonProperty("coin_exchange_id")]
        public string CoinExchangeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("coin_exchange_price")]
        public decimal CoinExchangePrice { get; set; } = 0;

        [JsonProperty("coin_exchange_volume")]
        public decimal CoinExchangeVolume { get; set; } = 0;

        [JsonProperty("coin_exchange_type")]
        // buy or sell
        public string CoinExchangeType { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
