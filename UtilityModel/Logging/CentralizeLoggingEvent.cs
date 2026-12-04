using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public static class CentralizeLogEventType
    {
        // use lower case with underscore as separator to be consistent
        // with other event types in the system
        public const string CriticalError = "critical_error";
        public const string ErrorClassified = "error_classified";
    }


    public class CentralizeLoggingEvent
    {
        [JsonProperty("event_id")]
        public string EventID { get; set; } = "";

        [JsonProperty("error_code")]
        public string ErrorCode { get; set; } = "";

        [JsonProperty("critical_error_id")]
        public string CriticalErrorID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("timestamp")]
        public DateTime TimestampUtc { get; set; }

        [JsonProperty("environment")]
        public string Environment { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("service_name")]
        public string ServiceName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("lambda_name")]
        public string LambdaName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("operation")]
        public string Operation { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("exception_type")]
        public string ExceptionType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("exception_message")]
        public string ExceptionMessage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("stack_trace")]
        public string StackTrace { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("aws_request_id")]
        public string AwsRequestID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("correlation_id")]
        public string CorrelationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("data")]
        public Dictionary<string, string>? Data { get; set; } = new();
    }

    public class CriticalErrorEvent: CentralizeLoggingEvent
    {
        [JsonProperty("event_type")]
        public string EventType { get; set; } = CentralizeLogEventType.CriticalError;
    }
}
