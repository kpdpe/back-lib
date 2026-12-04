using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class WeeklyUserOverview: UserOverview
    {
        [JsonProperty("daily_overviews")]
        public List<DailyUserOverview> DailyOverviews = new List<DailyUserOverview>();
    }
}
