using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class WeeklyOrganizationOverview : OrganizationOverview
    {
        [JsonProperty("daily_overviews")]
        public List<DailyOrganizationOverview> DailyOverviews = new List<DailyOrganizationOverview>();
    }
}
