using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Subscription.Model
{
    public abstract class ChannelService: BaseService
    {
        protected string _accountID = "";

        protected ChannelService()
            : base() 
        { 
        }

        protected ChannelService(ILambdaContext context)
          : base(context)
        {
        }

        public ChannelService(string accountID, ILambdaContext context)
         : base(context)
        {
            _accountID = accountID;
        }

        protected abstract string GetChannelType();
    }
}
