using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("CoinPocketCacheData")]
    public class CoinPocketCacheDataDb
    {
        [PrimaryKey]
        public string CoinPocketID { get; set; } = DefaultValue.EMPTY_STRING;

        // json strin that maps into MyCryptoCoinPocket  
        public string MyCryptoCoinPocket { get; set; } = DefaultValue.EMPTY_STRING;

        // coin addresses for someone else to send funds to this coin pocket
        public string ReceiveAddresses { get; set; } = DefaultValue.EMPTY_STRING;

        // transaction history - list of crypto transactions
        public string TransactionHistory { get; set; } = DefaultValue.EMPTY_STRING;

        public string BalanceDetails { get; set; } = DefaultValue.EMPTY_STRING;

        // transaction fee 
        public string FeeStructure { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
