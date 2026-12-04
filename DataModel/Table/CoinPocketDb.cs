using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("CoinPocket")]
    public class CoinPocketDb
    {
        [PrimaryKey]
        public string CoinPocketID { get; set; } = DefaultValue.EMPTY_STRING;

        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string CoinType { get; set; } = DefaultValue.EMPTY_STRING;

        public string PocketType { get; set; } = CryptoCoinPocketType.TypeToString(CryptoCoinPocketType.Type.Account);

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string RecoverPhrases { get; set; } = DefaultValue.EMPTY_STRING;

        public string ChainDetails { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = CoinPocketStatus.StatusToString(CoinPocketStatus.Status.Active);

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
