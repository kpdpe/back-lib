using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("LoyaltyOffer")]
    public class LoyaltyOfferDb
    {
        [PrimaryKey]
        public string LoyaltyOfferID { get; set; } = DefaultValue.EMPTY_STRING;

        public string GroupAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string LoyaltyID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Frequency { get; set; } = DefaultValue.EMPTY_STRING;

        public long FrequencyLimit { get; set; } = 0;

        public long UseCount { get; set; } = 0;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime StartDate { get; set; } = DefaultValue.MinValue();

        public DateTime EndDate { get; set; } = DefaultValue.MinValue();

        public DateTime UsedDate { get; set; } = DefaultValue.MinValue();

        public string DiscountValue { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
