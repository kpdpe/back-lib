using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class MonthlyUserOverview: UserOverview
    {
        [JsonProperty("weekly_overviews")]
        public List<WeeklyUserOverview> WeeklyOverviews = new List<WeeklyUserOverview>();

        [JsonProperty("daily_overviews")]
        public List<DailyUserOverview> DailyOverviews = new List<DailyUserOverview>();
    }
}
