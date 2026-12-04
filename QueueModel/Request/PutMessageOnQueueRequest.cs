using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Queue.Model
{
    public class PutOnQueueRequest : LambdaRequest
    {
        [JsonProperty("queue_url")]
        public string QueueUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payload")]
        public QueuePayload Payload { get; set; } = new QueuePayload();
    }

    public class PutOnMessageQueueRequest : LambdaRequest
    {
        [JsonProperty("queue_url")]
        public string QueueUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payload_json")]
        public string PayloadJson { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
