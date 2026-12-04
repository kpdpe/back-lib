using Newtonsoft.Json;
using ScanPay.DataModel.Model.Data;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.File.Model
{
    public class GetDisplayImagesRequest: GetImagesRequest
    {
        // batch starts with 1
        [JsonProperty("batch_index")]
        public int BatchIndex { get; set; } = 1;

        // batch size = 0 -> ALL
        [JsonProperty("batch_size")]
        public int BatchSize { get; set; } = 0;
    }
}
