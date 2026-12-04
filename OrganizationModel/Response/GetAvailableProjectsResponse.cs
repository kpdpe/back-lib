using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace ScanPay.Organization.Model
{
    public class GetAvailableProjectsResponse
    {
        [JsonProperty("total_project_count")]
        public int TotalProjectCount { get; set; } = 0;

        [JsonProperty("total_batche_count")]
        public int TotalBatchCount { get; set; } = 0;

        // batch starts with 1
        [JsonProperty("next_batch_index")]
        public int NextBatchIndex { get; set; } = 1;

        // batch size = 0 -> ALL
        [JsonProperty("batch_size")]
        public int BatchSize { get; set; } = 0;

        // batch size = 0 -> ALL
        [JsonProperty("projects")]
        public List<FundingProject> Projects { get; set; } = new List<FundingProject>();
    }
}
