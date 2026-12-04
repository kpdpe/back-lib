using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class AIImageGenerationResult
    {
        [JsonProperty("image_id")]
        public string ImageID { get; set; } = "";

        [JsonProperty("provider")]
        public string Provider { get; set; } = "openai";

        [JsonProperty("prompt")]
        public string Prompt { get; set; } = "";

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = "";

        [JsonProperty("image_uri")]
        public string ImageUri { get; set; } = "";

        [JsonProperty("status")]
        public string Status { get; set; } = "generated";
    }
}
