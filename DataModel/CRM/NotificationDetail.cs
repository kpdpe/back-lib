using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class NotificationDetail
    {
        [JsonProperty("notify_date")]
        public string NotifyDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notification_id")]
        public string ScheduleNotificationID { get; set; } = DefaultValue.EMPTY_STRING;

        // count of the notifications
        [JsonProperty("target_count")]
        public long TargetCount { get; set; } = 0;

        [JsonProperty("delivered")]
        public long Delivered { get; set; } = 0;

        [JsonProperty("opened")]
        public long Opened { get; set; } = 0;

        [JsonProperty("bounced")]
        public long Bounced { get; set; } = 0;
    }
}
