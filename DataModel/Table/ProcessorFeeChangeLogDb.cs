using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("ProcessorFeeTableChangeLog")]
    public class ProcessorFeeTableChangeLogDb
    {
        [PrimaryKey]
        public string ProcessorFeeTableChangeLogID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string ChangeByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProcessorFeeTableID { get; set; } = DefaultValue.EMPTY_STRING;

        public string FeeStructure { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
