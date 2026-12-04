using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CostStructure
    {
        [JsonProperty("per_transaction_amount")]
        public decimal PerTransactionAmount { get; set; } = 0;

        [JsonProperty("per_transaction_percent")]
        public decimal PerTransactionPercent { get; set; } = 0;

        [JsonProperty("per_transaction_min_amount")]
        public decimal PerTransactionMinAmount { get; set; } = 0;

        [JsonProperty("per_transaction_max_amount")]
        public decimal PerTransactionMaxAmount { get; set; } = 0;

        [JsonProperty("monthly")]
        public decimal Monthly { get; set; } = 0;

        [JsonProperty("annual")]
        public decimal Annual { get; set; } = 0;

        public decimal GetCost(decimal amount)
        {
            decimal cost = 0;

            if (PerTransactionPercent != 0)
            {
                cost += (PerTransactionPercent * amount) / 100;
            }

            if (PerTransactionAmount != 0)
            {
                cost += PerTransactionAmount;
            }

            if (cost < PerTransactionMinAmount)
            {
                cost = PerTransactionMinAmount;
            }

            if ((cost > PerTransactionMaxAmount) && (PerTransactionMaxAmount != 0))
            {
                cost = PerTransactionMaxAmount;
            }

            return cost;
        }
    }
}
