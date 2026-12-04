using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public sealed class FetchPagesRequest
    {
        [JsonProperty("urls")]
        public List<string> Urls { get; set; } = new();

        [JsonProperty("max_pages")]
        public int MaxPages { get; set; } = 3;

        [JsonProperty("max_chars_per_page")]
        public int MaxCharsPerPage { get; set; } = 4000;
    }

    public sealed class FetchPageResult
    {
        [JsonProperty("url")]
        public string Url { get; set; } = "";

        [JsonProperty("title")]
        public string Title { get; set; } = "";

        [JsonProperty("content")]
        public string Content { get; set; } = "";
    }
}
