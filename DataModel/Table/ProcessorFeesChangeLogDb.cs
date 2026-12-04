using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("ProcessorFeesTableChangeLog")]
    public class ProcessorFeesTableChangeLogDb
    {
        [PrimaryKey]
        public string ProcessorFeesTableChangeLogID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string ChangeByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProcessorFeesTableID { get; set; } = DefaultValue.EMPTY_STRING;

        public string FeesStructure { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
