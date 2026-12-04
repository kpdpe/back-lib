using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("InvestmentJournal")]
    public class InvestmentJournalDb
    {
        [PrimaryKey]

        public string JournalID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string InvestmentType { get; set; } = DefaultValue.EMPTY_STRING;
        
        public string InvestmentID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal Amount { get; set; } = 0;

        public string CurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        public string Country { get; set; } = DefaultValue.EMPTY_STRING;

        public string CountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(Model.CountryCode.Type.US);

        // transaction states: transfer-started, pending-settlement, settled, exchange-started, 
        // pending-exchange, exchanged, coin-receive-started, pending-coin-receive, coin-received, 
        // coin-sending-started, pending-coin-sent, coin-sent, coin-sent-received, currency-exchange-started,
        // currency-exchange-pending, currency-exchanged, 

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        public string CryptoWalletID { get; set; } = DefaultValue.EMPTY_STRING;

        public string CoinpocketID { get; set; } = DefaultValue.EMPTY_STRING;

        public string EntryType { get; set; } = DefaultValue.EMPTY_STRING;

        public string xReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        public string FundType { get; set; } = DefaultValue.EMPTY_STRING;

        public string FundToken { get; set; } = DefaultValue.EMPTY_STRING;

        public string FundTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        public string SettlementStatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime SettlementDate { get; set; } = DateTime.MinValue;

        public string CoinReceiveAddress { get; set; } = DefaultValue.EMPTY_STRING;

        public string PartnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PartnerWalletID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PartnerCryptoWalletID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PartnerCoinpocketID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PartnerCoinReceiveAddress { get; set; } = DefaultValue.EMPTY_STRING;

        // ID of fee journal
        public string FeeJournalID { get; set; } = DefaultValue.EMPTY_STRING;

        // ID of settlement journalID
        public string SettlementJournalID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ExchangePartner { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime ExchangeDate { get; set; } = DateTime.MinValue;

        public string ExchangeStatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string CoinExchangedDetails { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal CoinExchangedAmount { get; set; } = 0;

        public decimal CoinExchangedFee { get; set; } = 0;

        public string CoinExchangeID { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal CoinExchangePrice { get; set; } = 0;

        public decimal CoinExchangeVolume { get; set; } = 0;

        // buy or sell
        public string CoinExchangeType { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
