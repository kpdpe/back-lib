using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.TextMessaging.Model
{
    public class TextMessagesResponse :
        LambdaResponse
    {

        [Newtonsoft.Json.JsonProperty("next_token")] public string NextToken { get; set; } = "";

        [JsonProperty("batch")] public TextMessageBatchDb? Batch { get; set; }

        [JsonProperty("messages")]
        public List<TextMessageDb> Messages { get; set; } =
            new List<TextMessageDb>();
    }
}
