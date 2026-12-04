using System;
using System.Collections.Generic;
using System.Text;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;

namespace ScanPay.DataModel.Model
{
    [Alias("MyWallet")]
    public class WalletDb
    {
        [PrimaryKey]
        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        // owner of the wallet
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // created timestamp 
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last updated
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // maintain the default payment source for the wallet
        public WalletPaymentSource? DefaultPaymentSource { get; set; } = null;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
