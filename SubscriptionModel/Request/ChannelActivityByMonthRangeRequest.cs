using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Subscription.Model
{
    public class ChannelActivityByMonthRangeRequest : LambdaRequest
    {
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("start_date_time")]
        public DateTime? StartDate { get; set; } = null;

        [JsonProperty("end_date_time")]
        public DateTime? EndDate { get; set; } = null;
    }
}
