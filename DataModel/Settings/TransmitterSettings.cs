using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class TransmitterSettings
    {
        [JsonProperty("should_transmit")]
        public bool ShouldProcess { get; set; } = false;

        [JsonProperty("transmitters")]
        public List<Processor> Processors = new List<Processor>();
    }
}
