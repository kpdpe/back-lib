using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model.Table
{
    [Alias("Investment")]
    public class InvestmentDb
    {
        [PrimaryKey]
        public string InvestmentID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string InvestmentType { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string CountryCode { get; set; } = DefaultValue.EMPTY_STRING;

        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayoutStructure { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal TargetAmount { get; set; } = 0;

        public decimal FundedAmount { get; set; } = 0;
    }
}
