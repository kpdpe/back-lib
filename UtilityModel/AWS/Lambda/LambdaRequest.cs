using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public static class RequestSourceType
    {
        public const string Api = "api";
        public const string System = "system";
        public const string Internal = "internal";
        public const string Worker = "worker";
        public const string Scheduler = "scheduler";
        public const string Webhook = "webhook";
    }

    public static class PlatformType
    {
        public const string iOS = "ios";
        public const string Android = "android";
        public const string Web = "web";
    }

    public class LambdaRequest
    {
        [JsonProperty("request_source")]
        public string RequestSource { get; set; } = RequestSourceType.Api;

        [JsonProperty("correlation_id")]
        public string CorrelationID { get; set; } = FormatValue.NewID();

        [JsonProperty("system_ping")]
        public bool SystemPing { get; set; } = false;

        [JsonProperty("request_id")]
        public string RequestID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("client_version")]
        public string ClientVersion { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("platform")]
        public string Platform { get; set; } = PlatformType.Web;

        [JsonProperty("headers")]
        public Dictionary<string, string> Headers { get; set; }
            = new Dictionary<string, string>();
    }
}
