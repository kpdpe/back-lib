using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("RunningTotalFees")]
    public class RunningTotalFeesDb
    {
        [PrimaryKey]
        public string RunningTotalFeesID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string MonthYear { get; set; } = DefaultValue.EMPTY_STRING;

        public string FeeType { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal FeeAmount { get; set; } = 0;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
