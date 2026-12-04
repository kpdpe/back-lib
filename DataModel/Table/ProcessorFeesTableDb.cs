using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("ProcessorFeesTable")]
    public class ProcessorFeesTableDb
    {
        [PrimaryKey]
        public string ProcessorFeesTableID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string CreateByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Processor { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentMethod { get; set; } = DefaultValue.EMPTY_STRING;

        public string FeesStructure { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
