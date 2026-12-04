using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TicketEventTime
    {
        [JsonProperty("start_time")]
        public DateTime StartTime { get; set; } = DateTime.MinValue;

        [JsonProperty("end_time")]
        public DateTime EndTime { get; set; } = DateTime.MinValue;
    }
}
