using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ReferralInfo
    {
        [JsonProperty("referral_code")]
        public string ReferralCode { get; set; } = "";

        [JsonProperty("referrer_account_id")]
        public string ReferrerAccountID { get; set; } = "";

        [JsonProperty("referee_account_id")]
        public string RefereeAccountID { get; set; } = "";

        [JsonProperty("program_id")]
        public string ProgramID { get; set; } = "";

        [JsonProperty("program_name")]
        public string ProgramName { get; set; } = "";

        [JsonProperty("program_code")]
        public string ProgramCode { get; set; } = "";

        [JsonProperty("source_transaction_type")]
        public string SourceTransactionType { get; set; } = "";

        [JsonProperty("source_transaction_type_id")]
        public string SourceTransactionTypeID { get; set; } = "";

        [JsonProperty("subscription_id")]
        public string SubscriptionID { get; set; } = "";

        [JsonProperty("billing_cycle_number")]
        public int BillingCycleNumber { get; set; }

        [JsonProperty("subscription_amount")]
        public decimal SubscriptionAmount { get; set; }

        [JsonProperty("runway")]
        public string Runway { get; set; } = "";

        [JsonProperty("referrer_payout_count")]

        public long ReferrerPayoutCount { get; set; } = 0;

        [JsonProperty("referee_payout_count")]
        public long RefereePayoutCount { get; set; } = 0;
    }
}
