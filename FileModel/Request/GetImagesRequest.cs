using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.File.Model
{
    public class GetImagesRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;


        // ID for campaign.,,,etc. 
        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        // ID for project, campaign.,,,etc. 
        [JsonProperty("type_id")]
        public string TypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // batch starts with 1
        [JsonProperty("batch_index")]
        public int BatchIndex { get; set; } = 1;

        // batch size = 0 -> ALL
        [JsonProperty("batch_size")]
        public int BatchSize { get; set; } = 0;
    }
}

