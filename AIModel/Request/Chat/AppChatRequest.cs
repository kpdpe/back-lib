using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public class AppChatRequest : ChatRequest
    {
        [JsonProperty("creation_source")]
        public string? CreationSource { get; set; }

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("chat_type")]
        public string Type { get; set; } = ScanPay.DataModel.Model.ChatType.TypeToString(ScanPay.DataModel.Model.ChatType.Type.App);

        [JsonProperty("journey_instance_id")]
        public string JourneyInstanceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("journey_type")]
        public string JourneyType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("resource_type")]
        public string ResourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("resource_id")]
        public string ResourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("resource_name")]
        public string ResourceName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("resource_url")]
        public string ResourceUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("child_journey_instance_id")]
        public string ChildJourneyInstanceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("channel")]
        public string Channel { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ui_action")]
        public string UIAction { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("input_source")]
        public string InputSource { get; set; }
            = "chat";

        [JsonProperty("parameters")]
        public Dictionary<string, object?> Parameters { get; set; } = new();

        [JsonProperty("ui_submission")]
        public JourneyUISubmission? UISubmission { get; set; }
    }
}
