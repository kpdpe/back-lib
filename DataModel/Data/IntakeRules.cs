using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class IntakeRules
    {
        [JsonProperty("require_email")]
        public bool RequireEmail { get; set; } = true;

        [JsonProperty("require_tips")]
        public bool RequireTips { get; set; } = true;

        [JsonProperty("require_tracking_code")]
        public bool RequireTrackingCode { get; set; } = false;
    }
}
