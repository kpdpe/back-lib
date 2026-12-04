using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class YearlyOrganizationOverview: OrganizationOverview
    {
        [JsonProperty("monthly_overviews")]
        public List<MonthlyOrganizationOverview> MonthlyOverviews = new List<MonthlyOrganizationOverview>();
    }
}
