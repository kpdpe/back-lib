using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class JourneyUIResponse
    {
        [JsonProperty("schema_version")]
        public string SchemaVersion { get; set; } = "1.0";

        [JsonProperty("type")]
        public string Type { get; set; } =
            JourneyUIType.Form;

        [JsonProperty("id")]
        public string ID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("title")]
        public string Title { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("title_icon_image_url")]
        public string TitleIconImageUrl { get; set; } =
            DefaultValue.EMPTY_STRING;


        [JsonProperty("description")]
        public string Description { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("submit_action")]
        public string SubmitAction { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("submit_label")]
        public string SubmitLabel { get; set; } =
            "Continue";

        [JsonProperty("fields")]
        public List<JourneyFormField> Fields { get; set; } =
            new List<JourneyFormField>();
    }
}
