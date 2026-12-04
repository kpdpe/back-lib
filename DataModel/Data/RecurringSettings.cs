using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class RecurringSettings
    {
        [JsonProperty("frequency")]
        public string Frequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Onetime);

        [JsonProperty("recurring_interval")]
        public int RecurringInterval { get; set; } = 0;

        [JsonProperty("recurring_end_date")]
        public DateTime? RecurringEndDate { get; set; } = null;

        // recurring on specific day in the month or x week day for the month.  
        [JsonProperty("day_in_month")]
        public int RecurringDayInMonth { get; set; } = 0;

        // recurring on specific week of month.  
        [JsonProperty("week_in_month")]
        public int RecurringWeekInMonth { get; set; } = 0;

        // recurring on specific day in the week.  
        [JsonProperty("days_in_week")]
        public List<int> RecurringDayInWeek { get; set; } = new List<int>();
    }
}
