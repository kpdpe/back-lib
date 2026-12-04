using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model.Table
{
    [Alias("MyCryptoWallet")]
    public class CryptoWalletDb
    {
        [PrimaryKey]
        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string Processor { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
