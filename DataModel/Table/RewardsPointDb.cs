using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("RewardsPoint")]
    public class RewardsPointDb
    {
        [PrimaryKey]
        public string RewardsPointID { get; set; } = DefaultValue.EMPTY_STRING;

        public string GroupAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        public string RewardsID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PointValueRatio { get; set; } = DefaultValue.EMPTY_STRING;

        public long Points { get; set; } = 0;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
