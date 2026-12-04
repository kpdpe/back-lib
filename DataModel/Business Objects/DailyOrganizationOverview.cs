using Newtonsoft.Json;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class DailyOrganizationOverview : OrganizationOverview
    {
        [JsonProperty("hourly_sales")]
        public List<HourlySale> HourlySales = new List<HourlySale>();

        // 0-6 (sun-sat)
        [JsonProperty("day_of_week")]
        public int DayOfWeek = 0;
    }
}
