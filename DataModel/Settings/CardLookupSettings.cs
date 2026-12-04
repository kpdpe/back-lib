using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class CardLookupSettings
    {
        [JsonProperty("providers")]
        public List<Processor> Processors = new List<Processor>();
    }
}
