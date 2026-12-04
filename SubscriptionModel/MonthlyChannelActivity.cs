using Newtonsoft.Json;
using ScanPay.Organization.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Subscription
{
    public class ChannelActivity
    {
        [JsonProperty("created_count")]
        public long CreatedCount { get; set; } = 0;

        [JsonProperty("running_count")]
        public long RunningCount { get; set; } = 0;

        [JsonProperty("expired_count")]
        public long ExpiredCount { get; set; } = 0;
    }

    public class MonthlyChannelActivity
    {
        [JsonProperty("month")]
        public DateTime? Month { get; set; } = null;

        [JsonProperty("activity")]
        public ChannelActivity Activity { get; set; } = null;
    }
}
