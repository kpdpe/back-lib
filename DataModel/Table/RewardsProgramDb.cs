using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("RewardsProgram")]
    public class RewardsProgramDb
    {
        [PrimaryKey]
        public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string PointValueRatio { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
