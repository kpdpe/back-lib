using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ReferralCredit
    {
        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization")]
        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("subscription")]
        public string Subscription { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("post_date")]
        public DateTime? PostDate { get; set; } = null;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("year")]
        public string Year { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("year_month")]
        public string YearMonth { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("redeemed_date")]
        public DateTime? RedeemedDate { get; set; } = null;

        [JsonProperty("program")]
        public string Program { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("program_id")]
        public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("referral_code")]
        public string ReferralCode { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
