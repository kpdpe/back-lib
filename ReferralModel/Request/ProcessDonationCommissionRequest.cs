using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Referral.Model
{
    public class ProcessDonationCommissionRequest
    {
        [JsonProperty("source_transaction_id")]
        public string SourceTransactionID { get; set; } = DefaultValue.EMPTY_STRING;
        
        [JsonProperty("source_transaction_type")]                                                       
        public string SourceTransactionType { get; set; } = DefaultValue.EMPTY_STRING;
        
        [JsonProperty("source_transaction_type_id")]
        public string SourceTransactionTypeID { get; set; } = DefaultValue.EMPTY_STRING;
        
        [JsonProperty("referee_account_id")]
        public string RefereeAccountID { get; set; } = DefaultValue.EMPTY_STRING;
        
        [JsonProperty("referrer_account_id")]
        public string ReferrerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("referrer_referral_code")]
        public string ReferrerReferralCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("gross_amount")]  
        public decimal GrossAmount { get; set; } = 0m;
        
        [JsonProperty("platform_fee_amount")]
        public decimal PlatformFeeAmount { get; set; } = 0m;
        
        [JsonProperty("currency")]
        public string Currency { get; set; } = "USD";
    }

}
