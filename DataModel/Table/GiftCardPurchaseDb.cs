using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("GiftCardPurchase")]
    public class GiftCardPurchaseDb
    {
        [PrimaryKey]
        public string GiftCardPurchaseID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string GiftCardID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ReceiverAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PurchaserAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PurchaserAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public string ReceiverAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal Price { get; set; } = 0;

        public decimal Value { get; set; } = 0;

        public decimal Balance { get; set; } = 0;

        public string CurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        public string StatusState { get; set; } = "active";

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
