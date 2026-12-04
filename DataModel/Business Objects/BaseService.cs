using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class BaseService : BaseLambdaClass
    {
        protected BaseService()
         : base()
        {

        }

        protected BaseService(ILambdaContext context)
           : base(context)
        {
        }

        protected string GetMasterAccountID()
        {
            string accountID = "00000000-0000-0000-0000-000000000000";

            try
            {
                PlatformSettings? settings = AppConfigSettings.GetPlatformSettings(_context);
                if (settings != null)
                {
                    accountID = settings.MasterAccountID;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"FeesManager::GetMasterAccountID", ex, _context);
                throw;
            }
            return accountID;
        }
    }
}
