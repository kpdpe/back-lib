using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ReferralSettings
    {
        [JsonProperty("default_policy_code")]
        public string DefaultPayoutPolicyCode { get; set; }
            = "default-policy";

        [JsonProperty("default_program_code")]
        public string DefaultProgramCode { get; set; }
            = "default-program";

        [JsonProperty("referral_commission")]
        public ReferralCommissionSettings? ReferralCommission { get; set; } = null;
    }
}
