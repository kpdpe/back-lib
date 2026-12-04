using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class FeeStructure
    {
        [JsonProperty("per_transaction_amount")]
        public decimal PerTransactionAmount { get; set; } = 0;

        [JsonProperty("per_transaction_percent")]
        public decimal PerTransactionPercent { get; set; } = 0;

        [JsonProperty("per_transaction_min_amount")]
        public decimal PerTransactionMinAmount { get; set; } = 0;

        [JsonProperty("per_transaction_max_amount")]
        public decimal PerTransactionMaxAmount { get; set; } = 0;

        [JsonProperty("per_transaction_markup_amount")]
        public decimal PerTransactionMarkupAmount { get; set; } = 0;

        [JsonProperty("per_transaction_markup_percent")]
        public decimal PerTransactionMarkupPercent { get; set; } = 0;

        [JsonProperty("per_funding_percent")]
        public decimal PerFundingPercent { get; set; } = 0;

        [JsonProperty("per_funding_amount")]
        public decimal PerFundingAmount { get; set; } = 0;

        [JsonProperty("per_funding_min_amount")]
        public decimal PerFundingMinAmount { get; set; } = 0;

        [JsonProperty("per_funding_max_amount")]
        public decimal PerFundingMaxAmount { get; set; } = 0;

        [JsonProperty("monthly")]
        public decimal Monthly { get; set; } = 0;

        [JsonProperty("annual")]
        public decimal Annual { get; set; } = 0;

        [JsonProperty("currency")]
        public string Currency { get; set; } = CurrencyType.TypeToString(CurrencyType.Type.USD);

        public bool ValidTransactionFee()
        {
            return !((PerTransactionPercent == 0) && (PerTransactionAmount == 0) && (Monthly == 0) && (Annual == 0));
        }

        public bool ValidFundingFee()
        {
            return !((PerFundingPercent == 0) && (PerFundingAmount == 0) && (Monthly == 0) && (Annual == 0));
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

            if (fee < PerTransactionMinAmount)
            {
                fee = PerTransactionMinAmount;
            }

            if ((fee > PerTransactionMaxAmount) && (PerTransactionMaxAmount != 0))
            {
                fee = PerTransactionMaxAmount;
            }

            return fee;
        }

        protected decimal MarkupCost(decimal amount)
        {
            decimal fee = 0;

            if (PerTransactionPercent != 0)
            {
                fee += (PerTransactionPercent * amount) / 100;
            }

            if (PerTransactionAmount != 0)
            {
                fee += PerTransactionAmount;
            }

            if (PerTransactionMarkupPercent != 0)
            {
                fee += (PerTransactionMarkupPercent * amount) / 100;
            }

            if (PerTransactionMarkupAmount != 0)
            {
                fee += PerTransactionMarkupAmount;
            }

            if (PerTransactionAmount != 0)
            {
                fee += PerTransactionAmount;
            }

            if (fee < PerTransactionMinAmount)
            {
                fee = PerTransactionMinAmount;
            }

            if ((fee > PerTransactionMaxAmount) && (PerTransactionMaxAmount != 0))
            {
                fee = PerTransactionMaxAmount;
            }

            return fee;
        }

        protected decimal FundingCost(decimal amount)
        {
            decimal fee = 0;

            if (PerFundingPercent != 0)
            {
                fee += (PerFundingPercent * amount) / 100;
            }

            if (PerFundingAmount != 0)
            {
                fee += PerFundingAmount;
            }

            if (fee < PerFundingMinAmount)
            {
                fee = PerFundingMinAmount;
            }

            if ((fee > PerFundingMaxAmount) && (PerFundingMaxAmount != 0))
            {
                fee = PerFundingMaxAmount;
            }

            return fee;
        }

        public decimal GetMonthlyFee()
        {
            return Monthly;
        }

        public decimal GetAnnualFee()
        {
            return Annual;
        }

        public decimal GetFee(decimal amountToApplyFee)
        {
            decimal feeAmount = 0;

            if (ValidTransactionFee())
            {
                feeAmount = TransactionCost(amountToApplyFee);
            }
            else if (ValidFundingFee())
            {
                feeAmount = FundingCost(amountToApplyFee);
            }

            return feeAmount;
        }

        public decimal GetMarkupFee(decimal amountToApplyFee)
        {
            decimal feeAmount = 0;

            if (ValidTransactionFee())
            {
                feeAmount = MarkupCost(amountToApplyFee);
            }
            else if (ValidFundingFee())
            {
                feeAmount = FundingCost(amountToApplyFee);
            }

            return feeAmount;
        }
    }
}
