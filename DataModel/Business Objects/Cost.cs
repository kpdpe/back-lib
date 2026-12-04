using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class Cost : BaseLambdaClass
    {
        protected Cost()
            : base()
        {
        }

        public Cost(string transactionGroup, string feeID, CostStructure costStructure, ILambdaContext context)
            : base(context)
        {
            ID = feeID;
            TransactionGroup = transactionGroup;
            CostStructure = costStructure;
        }

        public string ID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransactionGroup { get; set; } = DefaultValue.EMPTY_STRING;

        public CostStructure CostStructure { get; set; } = new CostStructure();

        public decimal GetMonthly()
        {
            if (FormatValue.IsNull(CostStructure))
            {
                return 0;
            }

            return CostStructure.Monthly;
        }

        public decimal GetAnnual()
        {
            if (FormatValue.IsNull(CostStructure))
            {
                return 0;
            }

            return CostStructure.Annual;
        }

        public decimal Compute(decimal amount)
        {
            if (FormatValue.IsNull(CostStructure))
            {
                return 0;
            }

            return CostStructure.GetCost(amount);
        }
    }
}
