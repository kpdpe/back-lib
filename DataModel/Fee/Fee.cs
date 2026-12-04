using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class Fee: BaseLambdaClass
    {
        public Fee()
            : base()
        {
        }

        public Fee(string feeID, string feeType, FeeStructure feeStructure, ILambdaContext context)
            : base(context)
        {
            ID = feeID;
            Type = feeType;
            FeeStructure = feeStructure;
        }

        public string ID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        public FeeStructure FeeStructure { get; set; } = new FeeStructure();

        public decimal GetMonthly()
        {
            if (FormatValue.IsNull(FeeStructure))
            {
                return 0;
            }

            return FeeStructure.GetMonthlyFee();
        }

        public decimal GetAnnual()
        {
            if (FormatValue.IsNull(FeeStructure))
            {
                return 0;
            }

            return FeeStructure.GetAnnualFee();
        }

        public decimal Compute(decimal amountToApplyFee)
        {
            if (FormatValue.IsNull(FeeStructure))
            {
                return 0;
            }

            return FeeStructure.GetFee(amountToApplyFee);
        }
    }
}
