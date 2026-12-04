using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class AIRecommendedImage
    {
        [JsonProperty("image_id")]
        public string ImageID { get; set; } = FormatValue.NewID();

        [JsonProperty("prompt")]
        public string Prompt { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("style")]
        public string Style { get; set; } = "realistic";

        [JsonProperty("provider")]
        public string Provider { get; set; } = "openai";

        [JsonProperty("image_uri")]
        public string ImageUri { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("alt_text")]
        public string AltText { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("s3_bucket")]
        public string S3Bucket { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("s3_key")]
        public string S3Key { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_prompt")]
        public string SourcePrompt { get; set; } =
            DefaultValue.EMPTY_STRING;
    }
}
