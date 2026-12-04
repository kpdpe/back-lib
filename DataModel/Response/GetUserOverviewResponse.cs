using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class GetUserOverviewResponse
    {
        [JsonProperty("overview_cycle")]
        public string Cycle { get; set; } = OverviewCycle.TypeToString(OverviewCycle.Type.Daily);

        // one day data
        [JsonProperty("daily_overview")]
        public DailyUserOverview DailyOverview = null;

        // up to 31 day data
        [JsonProperty("monthly_overview")]
        public MonthlyUserOverview MonthlyOverview = null;

        // whole year data -- a paging framework might be needed if performance becomes an issue
        [JsonProperty("yearly_overview")]
        public YearlyUserOverview YearlyOverview = null;
    }
}
