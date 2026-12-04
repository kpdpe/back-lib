using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.File.Model
{
    public class GetImagesResponse : LambdaResponse
    {
        [JsonProperty("total_count")]
        public int TotalCount { get; set; } = 0;

        [JsonProperty("batch_count")]
        public int BatchCount { get; set; } = 0;

        // batch starts with 1
        [JsonProperty("next_batch_index")]
        public int NextBatchIndex { get; set; } = 1;

        // batch size = 0 -> ALL
        [JsonProperty("batch_size")]
        public int BatchSize { get; set; } = 0;

        // batch size = 0 -> ALL
        [JsonProperty("images")]
        public List<ImageFileAttributes> Images { get; set; } = new List<ImageFileAttributes>();
    }
}
