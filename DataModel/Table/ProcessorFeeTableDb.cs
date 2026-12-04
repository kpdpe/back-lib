using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("ProcessorFeeTable")]
    public class ProcessorFeeTableDb
    {
        [PrimaryKey]
        public string ProcessorFeeTableID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Processor { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentMethod { get; set; } = DefaultValue.EMPTY_STRING;

        public string BusinessCategory { get; set; } = DefaultValue.EMPTY_STRING;

        public string FeeStructure { get; set; } = DefaultValue.EMPTY_STRING;

        public string CostStructure { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime UpdateDate { get; set; } = DefaultValue.UtcNow();

        public string UpdateByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
