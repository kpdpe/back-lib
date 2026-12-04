using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("FeeTable")]
    public class FeeTableDb
    {
        [PrimaryKey]
        public string FeeTableID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime UpdateDate { get; set; } = DefaultValue.UtcNow();

        public string UpdateByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string FeeType { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string FeeStructure { get; set; } = DefaultValue.EMPTY_STRING;

        public string CostStructure { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
