using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class MonthlyOrganizationOverview: OrganizationOverview
    {
        [JsonProperty("weekly_overviews")]
        public List<WeeklyOrganizationOverview> WeeklyOverviews = new List<WeeklyOrganizationOverview>();

        [JsonProperty("daily_overviews")]
        public List<DailyOrganizationOverview> DailyOverviews = new List<DailyOrganizationOverview>();

    }
}
