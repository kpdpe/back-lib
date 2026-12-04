using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public class GetScheduledOutreachResponse: LambdaResponse
    {
        [JsonProperty("outreach_schedule")]
        public List<OutreachSchedule> OutreachSchedules
        {
            get;
            set;
        } = new();
    }
}
