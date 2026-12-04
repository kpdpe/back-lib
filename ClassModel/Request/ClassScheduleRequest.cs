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
    // base on iCal.NET

    public class ClassScheduleRequest : LambdaRequest
    {
        [JsonProperty("start_date")]
        public DateTime StartDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("class_id")]
        public string ClassID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
