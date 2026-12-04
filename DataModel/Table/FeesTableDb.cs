using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("FeesTable")]
    public class FeesTableDb
    {
        [PrimaryKey]
        public string FeesTableID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string CreateByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime UpdateDate { get; set; } = DefaultValue.UtcNow();

        public string UpdateByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentMethod { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        public string FeesStructure { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
