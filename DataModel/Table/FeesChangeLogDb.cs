using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("FeesChangeLog")]
    public class FeesChangeLogDb
    {
        [PrimaryKey]
        public string FeesChangeLogID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string ChangeByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string FeesStructures { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
