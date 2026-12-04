using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class YearlyUserOverview : UserOverview
    {
        [JsonProperty("monthly_overviews")]
        public List<MonthlyUserOverview> MonthlyOverviews = new List<MonthlyUserOverview>();
    }
}
