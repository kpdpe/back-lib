using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("FundingProject")]
    public class FundingProjectDb
    {
        [PrimaryKey]
        public string ProjectID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string StatusState { get; set; } = Model.FundingStatus.StatusToString(Model.FundingStatus.Status.Pending);

        public decimal RequestAmount { get; set; } = 0;

        public decimal FundedAmount { get; set; } = 0;

        public decimal PercentFunded { get; set; } = 0;

        public int NumberOfFunders { get; set; } = 0;

        public string Country { get; set; } = DefaultValue.EMPTY_STRING;

        public string CountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(DataModel.Model.CountryCode.Type.US);

        public string CurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        public string Contact { get; set; } = DefaultValue.EMPTY_STRING;

        public string Payout { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
