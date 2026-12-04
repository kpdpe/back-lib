using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("RunningTotal")]
    public class RunningTotalDb
    {
        [PrimaryKey]
        public string RunningTotalID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string MonthYear { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal Overall { get; set; } = 0;

        public decimal OverallCash { get; set; } = 0;

        public decimal OverallCreditCard { get; set; } = 0;

        public decimal OverallDebitCard { get; set; } = 0;

        public decimal OverallACH { get; set; } = 0;

        public decimal OverallCrypto { get; set; } = 0;

        public decimal OverallRewards { get; set; } = 0;

        public decimal OverallRewardsPoints { get; set; } = 0;

        public decimal OverallGiftCard { get; set; } = 0;

        public decimal OverallReloadableCard { get; set; } = 0;

        public decimal OverallDiscount { get; set; } = 0;

        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
