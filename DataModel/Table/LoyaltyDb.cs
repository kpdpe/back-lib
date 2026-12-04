using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

using ScanPay.Utility.Model;

namespace ScanPay.DataModel.Model
{
    [Alias("Loyalty")]
    public class LoyaltyDb
    {
        [PrimaryKey]
        public string LoyaltyID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Industry { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string DiscountValue { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime StartDate { get; set; } = DefaultValue.MinValue();

        public DateTime EndDate { get; set; } = DefaultValue.MinValue();

        public string Frequency { get; set; } = DefaultValue.EMPTY_STRING;

        public long FrequencyLimit { get; set; } = 0;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
