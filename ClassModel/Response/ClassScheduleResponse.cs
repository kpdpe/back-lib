using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Class.Model
{
    public class ClassScheduleResponse : LambdaResponse
    {
        [JsonProperty("schedule")]
        public List<DateTime> Schedule { get; set; } = new();

        [JsonProperty("occurrences")]
        public List<string> Occurrences { get; set; } = new();
    }
}
