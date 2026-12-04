using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ReferralDiscount
    {
        [JsonProperty("referee_account_id")]
        public string RefereeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Unused);

        [JsonProperty("use_date")]
        public DateTime? UseDate { get; set; } = null;
    }
}
