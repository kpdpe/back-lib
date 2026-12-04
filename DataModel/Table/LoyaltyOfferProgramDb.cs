using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("LoyaltyOfferProgram")]
    public class LoyaltyOfferProgramDb
    {
        [PrimaryKey]
        public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string Frequency { get; set; } = DefaultValue.EMPTY_STRING;

        public long FrequencyLimit { get; set; } = 0;

        public string DiscountValue { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
