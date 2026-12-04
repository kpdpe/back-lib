using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.DataModel.Model
{
    public abstract class TransactionRevenue
    {
#if false
        // force access through method
        private FeeTypeItem _feeTypeItem = null;
#endif

        protected ILambdaContext? _context = null; 
        protected string _accountType = AccountType.TypeToString(AccountType.Type.Organization);
    
        // force explicit construction
        protected TransactionRevenue(){ }

        public TransactionRevenue(string accountType, ILambdaContext context) 
        {
            _accountType = accountType;
            _context = context;
        }

        public abstract string GetRevenueModel();

#if false
        public FeeStructure GetFeeStructure()
        {
            FeeStructure feeStructure = null;
            FeeTypeItem feeType = GetFeeTypeItem($"{_accountType}-{GetRevenueModel()}");
            if (FormatValue.NotNull(feeType))
            {
                feeStructure = feeType.FeeStructure;
            }
            return feeStructure;
        }

        public CostStructure GetCostStructure()
        {
            CostStructure costStructure = null;
            FeeTypeItem feeType = GetFeeTypeItem($"{_accountType}-{GetRevenueModel()}");
            if (FormatValue.NotNull(feeType))
            {
                costStructure = feeType.CostStructure;
            }
            return costStructure;
        }

        protected FeeTypeItem GetFeeTypeItem(string feeType) 
        { 
            if(FormatValue.IsNull(_feeTypeItem))
            {
                _feeTypeItem = new FeeTypeItem(feeType, _context);
            }

            return _feeTypeItem;
        }
#endif

        public static TransactionRevenue? GetInstance(string revenueModel, string accountType, ILambdaContext context)
        {
            TransactionRevenue? model = null;
            switch (TransactionRevenueType.StringToType(revenueModel))
            {
                case TransactionRevenueType.Type.PayerCover: model = new PayerCoverRevenue(accountType, context); break;
                case TransactionRevenueType.Type.Tipping: model = new TippingRevenue(accountType, context); break;
                default: break;
            }

            return model;
        }
    }

    public class TippingRevenue : TransactionRevenue
    {
        // force explicit construction
        protected TippingRevenue() { }

        public TippingRevenue(string accountType, ILambdaContext context)
            : base(accountType, context)
        {
        }
 
        public override string GetRevenueModel()
        {
            return TransactionRevenueType.TypeToString(TransactionRevenueType.Type.Tipping);
        }
    }

    public class PayerCoverRevenue : TransactionRevenue
    {
        // force explicit construction
        protected PayerCoverRevenue() { }

        public PayerCoverRevenue(string accountType, ILambdaContext context)
            : base(accountType, context)
        {
        }

        public override string GetRevenueModel()
        {
            return TransactionRevenueType.TypeToString(TransactionRevenueType.Type.PayerCover);
        }
    }
}
