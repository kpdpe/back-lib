using Newtonsoft.Json;
using System;

namespace ScanPay.TextMessaging.Model
{
    public class ScheduleTextMessageRequest :
        SendTextMessageRequest
    {
        [JsonProperty("scheduled_at_utc")]
        public DateTime ScheduledAtUtc { get; set; }
    }
}
