using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class FreeTrial
    {
        // free_trial_id = account_id
        [JsonProperty("free_trial_id")]
        public string FreeTrialID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("number_of_days")]
        public long NumberOfDays { get; set; } = 0;

        [JsonProperty("start_date")]
        public DateTime StartDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("end_date")]
        public DateTime EndDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("upgrade_date")]
        public DateTime? UpgradeDate { get; set; } = null;

        [JsonProperty("upgraded")]
        public bool Upgraded { get; set; } = false;

        [JsonProperty("upgrade_to_subscription")]
        public string UpgradeToSubscription { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
