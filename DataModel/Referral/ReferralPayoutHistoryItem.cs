using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ReferralPayoutHistoryItem
    {
        [JsonProperty("payout_batch_id")]
        public string PayoutBatchID { get; set; } = string.Empty;

        [JsonProperty("payout_transaction_id")]
        public string PayoutTransactionID { get; set; } = string.Empty;

        [JsonProperty("paid_date")]
        public DateTime? PaidDate { get; set; }

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; } = "USD";

        [JsonProperty("commission_count")]
        public int CommissionCount { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; } = "paid";
    }
}
