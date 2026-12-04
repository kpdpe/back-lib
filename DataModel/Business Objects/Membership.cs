using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model.Business_Objects;
using ScanPay.DataModel.Model.Table;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public abstract class Membership
    {
        // force access through method
        private FeeTypeItem _feeTypeItem = null;

        protected ILambdaContext _context = null;
        protected string _accountType = AccountType.TypeToString(AccountType.Type.Organization);

        protected Membership() { }

        public Membership(string accountType, ILambdaContext context)
        {
            _accountType = accountType;
            _context = context;
        }

        public abstract string GetMembership();

        public FeeStructure GetFeeStructure()
        {
            FeeStructure feeStructure = null;
            FeeTypeItem feeType = GetFeeTypeItem($"{_accountType}-{GetMembership()}");
            if (FormatValue.NotNull(feeType))
            {
                feeStructure = feeType.FeeStructure;
            }
            return feeStructure;
        }

        public static Membership GetInstance(string membeshipString, string accountType, ILambdaContext context)
        {
            Membership membership = null;
            switch (MembershipType.StringToType(membeshipString))
            {
                case MembershipType.Type.Free: membership = new FreeMembership(accountType, context); break;
                case MembershipType.Type.Basic: membership = new BasicMembership(accountType, context); break;
                case MembershipType.Type.Plus: membership = new PlusMembership(accountType, context); break;
                case MembershipType.Type.Premium: membership = new PremiumMembership(accountType, context); break;
                case MembershipType.Type.PremiumPlus: membership = new PremiumPlusMembership(accountType, context); break;
                default: break;
            }

            return membership;
        }

        protected FeeTypeItem GetFeeTypeItem(string feeType)
        {
            if (FormatValue.IsNull(_feeTypeItem))
            {
                _feeTypeItem = new FeeTypeItem(feeType, _context);
            }

            return _feeTypeItem;
        }
    }

    public class FreeMembership : Membership
    {
        // force explicit construction
        protected FreeMembership() { }

        public FreeMembership(string accountType, ILambdaContext context)
            : base(accountType, context)
        {
        }

        public override string GetMembership()
        {
            return MembershipType.TypeToString(MembershipType.Type.Free);
        }
    }

    public class BasicMembership : Membership
    {
        // force explicit construction
        protected BasicMembership() { }

        public BasicMembership(string accountType, ILambdaContext context)
            : base(accountType, context)
        {
        }

        public override string GetMembership()
        {
            return MembershipType.TypeToString(MembershipType.Type.Basic);
        }
    }

    public class PlusMembership : Membership
    {
        // force explicit construction
        protected PlusMembership() { }

        public PlusMembership(string accountType, ILambdaContext context)
            : base(accountType, context)
        {
        }

        public override string GetMembership()
        {
            return MembershipType.TypeToString(MembershipType.Type.Plus);
        }
    }

    public class PremiumMembership : Membership
    {
        // force explicit construction
        protected PremiumMembership() { }

        public PremiumMembership(string accountType, ILambdaContext context)
            : base(accountType, context)
        {
        }

        public override string GetMembership()
        {
            return MembershipType.TypeToString(MembershipType.Type.Premium);
        }
    }

    public class PremiumPlusMembership : Membership
    {
        // force explicit construction
        protected PremiumPlusMembership() { }

        public PremiumPlusMembership(string accountType, ILambdaContext context)
            : base(accountType, context)
        {
        }

        public override string GetMembership()
        {
            return MembershipType.TypeToString(MembershipType.Type.PremiumPlus);
        }
    }
}
