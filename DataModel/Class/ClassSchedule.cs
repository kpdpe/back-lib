using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ClassSchedule
    {
        [JsonProperty("recurrence_rule")]
        public string? RecurrenceRule { get; set; }

        [JsonProperty("time_zone")]
        public string? TimeZone { get; set; }

        // "Monthly, Weekly, Daily"
        [JsonProperty("frequency")]
        public string Frequency { get; set; } = DefaultValue.EMPTY_STRING;

        // spacing beween each occurrence
        [JsonProperty("interval")]
        public int Interval { get; set; } = 1;

        // "Sunday", "Monday",...., etc
        [JsonProperty("by_day")]
        public List<string> ByDay { get; set; } = new List<string>();

        [JsonProperty("by_month_day")]
        public List<int> ByMonthDay { get; set; } = new List<int>();

        [JsonProperty("by_week_no")]
        public List<int> ByWeekNo { get; set; } = new List<int>();

        // set position
        [JsonProperty("by_position")]
        public int? BySetPosition { get; set; }

        // default to 10 schedule. 
        [JsonProperty("count")]
        public int Count { get; set; } = 10;
    }
}
