using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("Rewards")]
    public class RewardsDb
    {
        [PrimaryKey]
        public string RewardsID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        public string PointValueRatio { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime? StartDate { get; set; } = null;

        public DateTime? EndDate { get; set; } = null;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Industry { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
