using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("LoyaltyOfferJournal")]
    public class LoyaltyOfferJournalDb
    {
        [PrimaryKey]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string SourceReference { get; set; } = DefaultValue.EMPTY_STRING;

        public string SourceReferenceAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string GroupAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string GroupAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public string LoyaltyID { get; set; } = DefaultValue.EMPTY_STRING;

        public string LoyaltyOfferID { get; set; } = DefaultValue.EMPTY_STRING;

        public string DiscountCode { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal DiscountAmount { get; set; } = 0;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
