using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class DeviceDetail
    {
        // Device Model (SMG-950U, iPhone10,6)
        [JsonProperty("device_model")]
        public string DeviceModel { get; set; } = DefaultValue.EMPTY_STRING;

        // Manufacturer (Samsung)
        [JsonProperty("manufacturer")]
        public string Manufacturer { get; set; } = DefaultValue.EMPTY_STRING;

        // Device Name (Motz's iPhone)
        [JsonProperty("device_name")]
        public string DeviceName { get; set; } = DefaultValue.EMPTY_STRING;

        // Operating System Version Number (7.0)
        [JsonProperty("version")]
        public string Version { get; set; } = DefaultValue.EMPTY_STRING;

        // Device Type (Physical)
        [JsonProperty("device_type")]
        public string DeviceType { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
