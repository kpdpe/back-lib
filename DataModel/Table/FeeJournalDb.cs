using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("FeeJournal")]
    public class FeeJournalDb
    {
        [PrimaryKey]
        public string FeeJournalID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public string SettlementID { get; set; } = DefaultValue.EMPTY_STRING;

        // credit or debit
        public string EntryType { get; set; } = DefaultValue.EMPTY_STRING;

        public string FeeType { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentMethod { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal FeeAmount { get; set; } = 0;

        public FeeStructure FeeStructure { get; set; } = new FeeStructure();

        public string MonthYear { get; set; } = DefaultValue.EMPTY_STRING;

        // collected, pending
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string CountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(DataModel.Model.CountryCode.Type.US);

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
