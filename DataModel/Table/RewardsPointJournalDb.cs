using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("RewardsPointJournal")]
    public class RewardsPointJournalDb
    {
        [PrimaryKey]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string SourceReference { get; set; } = DefaultValue.EMPTY_STRING;

        public string SourceReferenceAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string EntryType { get; set; } = "credit";

        public long Points { get; set; } = 0;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public string RewardsPointID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal RewardsValue { get; set; } = 0;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
