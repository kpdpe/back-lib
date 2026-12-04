using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Referral.Model
{
    public class GetRedeemedCreditHistoryResponse : LambdaResponse
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("year")]
        public long Year { get; set; } = 0;

        [JsonProperty("month")]
        public long Month { get; set; } = 0;

        [JsonProperty("redeemed_amount")]
        public decimal RedeemedAmount { get; set; } = 0;

        [JsonProperty("referral_credits")]
        public List<ReferralCredit> ReferralCredits { get; set; } = new List<ReferralCredit>();
    }
}
