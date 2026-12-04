using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("GiftCardJournal")]
    public class GiftCardJournalDb
    {
        [PrimaryKey]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string GiftCardID { get; set; } = DefaultValue.EMPTY_STRING;

        public string GiftCardPurchaseID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        public string GroupAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public string GroupAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal StartingBalance { get; set; } = 0;

        public decimal RemainingBalance { get; set; } = 0;

        public decimal AmountPaid { get; set; } = 0;

        public string SourceReference { get; set; } = DefaultValue.EMPTY_STRING;

        public string SourceReferenceAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string CurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
