using Newtonsoft.Json;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class DailyUserOverview : UserOverview
    {
        [JsonProperty("spend_categories")]
        public List<SpendCategory> SpendCategories = new List<SpendCategory>();

        // 0-6 (sun-sat)
        [JsonProperty("day_of_week")]
        public int DayOfWeek = 0;
    }
}
