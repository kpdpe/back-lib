using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("ReloadableCardJournal")]
    public class ReloadableCardJournalDb
    {
        [PrimaryKey]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string ReloadableCardID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ReloadableCardPurchaseID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        public string GroupAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public string GroupAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal StartingBalance { get; set; } = 0;

        public decimal RemainingBalance { get; set; } = 0;

        public decimal AmountPaid { get; set; } = 0;

        public decimal LoadAmount { get; set; } = 0;

        public string SourceReference { get; set; } = DefaultValue.EMPTY_STRING;

        public string SourceReferenceAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        public string CurrencyCode { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
