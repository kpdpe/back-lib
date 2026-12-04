using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public class AIImageGenerationRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("prompt")]
        public string Prompt { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("style")]
        public string Style { get; set; } = "realistic";

        [JsonProperty("size")]
        public string Size { get; set; } =
            "800x533";

        [JsonProperty("purpose")]
        public string Purpose { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("title")]
        public string Title { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("tagline")]
        public string Tagline { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("subject")]
        public string Subject { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("settings")]
        public string Setting { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("emotion")]
        public string Emotion { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("visual_theme")]
        public string VisualTheme { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("lighting")]
        public string Lighting { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("composition")]
        public string Composition { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("camera_style")]
        public string CameraStyle { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("color_palette")]
        public string ColorPalette { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("avoid")]
        public List<string> Avoid { get; set; } =
            new List<string>();
    }
}
