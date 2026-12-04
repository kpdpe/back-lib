using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public class GetConversationOutreachSchedulesResponse
    {
        [JsonProperty("outreach_schedule")]
        public List<OutreachSchedule> OutreachSchedules
        {
            get;
            set;
        } = new();
    }
}
