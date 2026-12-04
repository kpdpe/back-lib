using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("ReloadableCardPurchase")]
    public class ReloadableCardPurchaseDb
    {
        [PrimaryKey]
        public string ReloadableCardPurchaseID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string ReloadableCardID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PurchaserAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PurchaserAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal AvailableBalance { get; set; } = 0;

        public decimal PendingBalance { get; set; } = 0;

        public string CurrencyCode { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = "active";

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
