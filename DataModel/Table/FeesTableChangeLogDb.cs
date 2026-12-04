using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("FeesTableChangeLog")]
    public class FeesTableChangeLogDb
    {
        [PrimaryKey]
        public string FeesTableChangeLogID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string ChangeByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string FeesTableID { get; set; } = DefaultValue.EMPTY_STRING;

        public string FeesStructure { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
