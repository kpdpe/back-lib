using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("Fees")]
    public class FeesDb
    {
        [PrimaryKey]
        public string FeesID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string MonthYear { get; set; } = DefaultValue.EMPTY_STRING;

        #region Transfer-In Charges
        public decimal InFromChargeCard { get; set; } = 0;

        public decimal InFromBankAccount { get; set; } = 0;

        public decimal InFromRetailStore { get; set; } = 0;

        public decimal InFromUser { get; set; } = 0;
        #endregion

        #region Transfer-Out Charges
        public decimal OutToBankAccount { get; set; } = 0;

        public decimal OutToRetailStore { get; set; } = 0;

        public decimal OutToUser { get; set; } = 0;
        #endregion

        public decimal ScanAndGo { get; set; } = 0;

        public decimal ReloadableCardPurchase { get; set; } = 0;

        public decimal BasicMembership { get; set; } = 0;

        public decimal PlusMembership { get; set; } = 0;

        public decimal PremiumMembership { get; set; } = 0;

        public decimal PremiumPlusMembership { get; set; } = 0;
    }
}