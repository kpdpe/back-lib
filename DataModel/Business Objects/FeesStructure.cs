using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class FeesStructure
    {
        [JsonProperty("per_transaction_amount")]
        public decimal PerTransactionAmount { get; set; } = 0;

        [JsonProperty("per_transaction_percent")]
        public decimal PerTransactionPercent { get; set; } = 0;

        [JsonProperty("per_load_percent")]
        public decimal PerLoadPercent { get; set; } = 0;

        [JsonProperty("per_load_amount")]
        public decimal PerLoadAmount { get; set; } = 0;

        [JsonProperty("per_load_min_amount")]
        public decimal PerLoadMinAmount { get; set; } = 0;

        [JsonProperty("per_load_max_amount")]
        public decimal PerLoadMaxAmount { get; set; } = 0;

        [JsonProperty("monthly")]
        public decimal Monthly { get; set; } = 0;

        [JsonProperty("annual")]
        public decimal Annual { get; set; } = 0;

        public bool ValidTransactionFees()
        {
            return !((PerTransactionPercent == 0) && (PerTransactionAmount == 0) && (Monthly == 0) && (Annual == 0));
        }

        public bool ValidLoadFees()
        {
            return !((PerLoadPercent == 0) && (PerLoadAmount == 0) && (Monthly == 0) && (Annual == 0));
        }


        protected decimal TransactionCost(decimal amount)
        {
            decimal fee = 0;

            if (PerTransactionPercent != 0)
            {
                fee += (PerTransactionPercent * amount)/100;
            }

            if (PerTransactionAmount != 0)
            {
                fee += PerTransactionAmount;
            }

            return fee;
        }

        protected decimal LoadCost(decimal amount)
        {
            decimal fee = 0;

            if (PerLoadPercent != 0)
            {
                fee += (PerLoadPercent * amount) / 100;
            }

            if (PerLoadAmount != 0)
            {
                fee += PerLoadAmount;
            }

            if (fee < PerLoadMinAmount)
            {
                fee = PerLoadMinAmount;
            }

            if (fee > PerLoadMaxAmount)
            {
                fee = PerLoadMaxAmount;
            }


            return fee;
        }

        public decimal GetMonthlyFees()
        {
            return Monthly;
        }

        public decimal GetAnnualFees()
        {
            return Annual;
        }

        public decimal GetTransactionFees(decimal amount)
        {
            return TransactionCost(amount);
        }

        public decimal GetLoadFees(decimal amount)
        {
            return LoadCost(amount);
        }
    }
}
