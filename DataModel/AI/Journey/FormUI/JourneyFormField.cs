using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ScanPay.Utility.Model;


namespace ScanPay.DataModel.Model
{
    public class JourneyFormField
    {
        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("label")]
        public string Label { get; set; } = "";

        [JsonProperty("icon_image_url")]
        public string IconImageUrl { get; set; } = "";

        [JsonProperty("type")]
        public string Type { get; set; } = "";

        [JsonProperty("required")]
        public bool Required { get; set; }

        [JsonProperty(
            "value",
            NullValueHandling = NullValueHandling.Ignore)]
        public object? Value { get; set; }

        [JsonProperty(
            "default_value",
            NullValueHandling = NullValueHandling.Ignore)]
        public object? DefaultValue { get; set; }

        [JsonProperty(
            "placeholder",
            NullValueHandling = NullValueHandling.Ignore)]
        public string Placeholder { get; set; } = "";

        [JsonProperty(
            "help_text",
            NullValueHandling = NullValueHandling.Ignore)]
        public string HelpText { get; set; } = "";

        [JsonProperty("display_order")]
        public int DisplayOrder { get; set; }

        [JsonProperty(
            "options",
            NullValueHandling = NullValueHandling.Ignore)]
        public List<JourneyFormOption> Options { get; set; }
            = new();

        [JsonProperty(
            "validation",
            NullValueHandling = NullValueHandling.Ignore)]
        public JourneyFieldValidation? Validation { get; set; }

        // NEW
        [JsonProperty(
            "error",
            NullValueHandling = NullValueHandling.Ignore)]
        public string Error { get; set; } = "";
    }
}
