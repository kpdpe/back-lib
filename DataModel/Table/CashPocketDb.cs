using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("CashPocket")]
    public class CashPocketDb
    {
        [PrimaryKey]
        public string CashPocketID { get; set; } = DefaultValue.EMPTY_STRING;

        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        public string CurrencyType { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        public string UpdatedByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string UpdatedByAccountCountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(DataModel.Model.CountryCode.Type.US);

        public string CurrencyJson { get; set; } = DefaultValue.EMPTY_STRING;

        public string PendingBalance { get; set; } = DefaultValue.EMPTY_STRING;

        public string AvailableBalance { get; set; } = DefaultValue.EMPTY_STRING;

        public string AvailableBalanceValueDescription { get; set; } = DefaultValue.EMPTY_STRING;

        public string PendingBalanceValueDescription { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
