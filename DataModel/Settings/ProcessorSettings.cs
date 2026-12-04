using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{

    public class ProcessorSettings
    {
        [JsonProperty("charge_card_processor")]
        public string ChargeCardProcessor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ach_processor")]
        public string ACHProcessor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("crypto_processor")]
        public string CryptoProcessor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("should_process")]
        public bool ShouldProcess { get; set; } = false;

        [JsonProperty("processors")]
        public List<Processor> Processors = new List<Processor>();
    }
}
