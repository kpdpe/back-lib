using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ScanPay.DataModel.Model;

namespace ScanPay.Referral.Model
{
    public class UpdateReferralRequest : LambdaRequest
    {
        [JsonProperty("referral_id")]
        public string ReferralID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("referral")]
        public DataModel.Model.Referral Referral { get; set; } = null;
    }
}
