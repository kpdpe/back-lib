using Amazon.Lambda.Core;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public abstract class AppConfigType : AWSBaseClass
    {
        protected string _appName = "";
        protected string _environment = "";

        public AppConfigType(string appName, string environment, ILambdaContext? context = null)
            : base(context)
        {
            _appName = appName;
            _environment = environment;
            _context = context;
        }

        protected AppConfigType(ILambdaContext? context = null)
            : base(context)
        {
            _context = context;
        }

        public abstract string GetConfigType();
    }
}
