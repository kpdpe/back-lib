using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Referral.Model
{
    public class AwardSubscriptionReferralCommissionRequest
    {
        [JsonProperty("source_transaction_id")]
        public string SourceTransactionID { get; set; } = DefaultValue.EMPTY_STRING;
        
        [JsonProperty("source_transaction_type_id")]
        public string SourceTransactionTypeID { get; set; } = DefaultValue.EMPTY_STRING;
        
        [JsonProperty("referee_id")]
        public string RefereeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("subscription_amount")]
        public decimal SubscriptionAmount { get; set; } = 0m;
    }
}
