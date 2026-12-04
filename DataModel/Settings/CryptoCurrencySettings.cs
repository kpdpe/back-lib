using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class SupportedCoin
    {
        [JsonProperty("coin_type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("coin_symbol")]
        public string Symbol { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("coin_font")]
        public string Font { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("coin_font_family")]
        public string FontFamily { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class CryptoCurrencySettings
    {
        [JsonProperty("platform")]
        public string Platform { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.NBitcoin);

        [JsonProperty("network")]
        public string Network { get; set; } = CryptoNetworkType.TypeToString(CryptoNetworkType.Type.Main);

        [JsonProperty("connection_type")]
        public string ConnectionType { get; set; } = CryptoConnectionType.TypeToString(CryptoConnectionType.Type.Http);

        [JsonProperty("receive_addresses_per_coinpocket")]
        public int ReceiveAddressesPerCoinPocket = 5;

        [JsonProperty("supported_coins")]
        public List<SupportedCoin> SupportedCoins { get; set; } = new List<SupportedCoin>();
    }
}
