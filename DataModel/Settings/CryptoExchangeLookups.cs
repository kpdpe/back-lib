using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CryptoExchangeLookupSettings
    {
        [JsonProperty("providers")]
        public List<ScanPay.DataModel.Model.Processor> Processors = new List<ScanPay.DataModel.Model.Processor>();
    }
}
