using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("CacheData")]
    public class CacheDataDb
    {
        [PrimaryKey]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountSummary { get; set; } = DefaultValue.EMPTY_STRING;

        public string Profile { get; set; } = DefaultValue.EMPTY_STRING;

        public string MonthlyJournalEntries { get; set; } = DefaultValue.EMPTY_STRING;

        public string Contacts { get; set; } = DefaultValue.EMPTY_STRING;

        public string Wallet { get; set; } = DefaultValue.EMPTY_STRING;

        public string CryptoWallet { get; set; } = DefaultValue.EMPTY_STRING;

        public string FundRequests { get; set; } = DefaultValue.EMPTY_STRING;

        public string ReceiptRequests { get; set; } = DefaultValue.EMPTY_STRING;

        public string Messages { get; set; } = DefaultValue.EMPTY_STRING;

        public string RewardsPoints { get; set; } = DefaultValue.EMPTY_STRING;

        public string LoyaltyOffers { get; set; } = DefaultValue.EMPTY_STRING;

        public string GiftCards { get; set; } = DefaultValue.EMPTY_STRING;

        public string ReloadableCards { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();
    }
}
