using Amazon;
using Amazon.Lambda.Core;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class EnvironmentVariables
    {
        private const string RUNWAY_TYPE = "runway_type";
        private const string ACCOUNT_NUMBER = "account_number";
        private const string REGION = "region";
        
        private ILambdaContext _context = null;

        private static EnvironmentVariables _instance = null;
        private Dictionary<string, string> _dictVariables = new Dictionary<string, string>();

        public EnvironmentVariables(ILambdaContext context)
        {
            _context = context;

            if (FormatValue.IsNull(_context))
            {
                _dictVariables.Add(RUNWAY_TYPE, EnvironmentType.TypeToString(EnvironmentType.Type.Development));
                _dictVariables.Add(ACCOUNT_NUMBER, "");
                _dictVariables.Add(REGION, "us-east-1");
            }
            else
            {
                LoadVariables(context);
            }
        }

        protected void LoadVariables(ILambdaContext context)
        {
            // extract info from invokedarn
            if (FormatValue.NotNull(_context))
            {
                _dictVariables.Add(RUNWAY_TYPE, AWSBaseClass.GetAlias(context));
                _dictVariables.Add(ACCOUNT_NUMBER, AWSBaseClass.GetAccountNumber(context));
                _dictVariables.Add(REGION, AWSBaseClass.GetRegion(context));
            }
        }

        public RegionEndpoint RegionEndpoint
        {
            get
            {
                return Amazon.RegionEndpoint.GetBySystemName(EnvironmentVariables.GetInstance(_context).Region);
            }
        }

        public string RunwayType { get { return _dictVariables[RUNWAY_TYPE]; } }
        
        public string Region { get { return _dictVariables[REGION]; } }

        public string AccountNumber { get { return _dictVariables[ACCOUNT_NUMBER]; } }

        public ILambdaContext Context
        {
            get { return _context;  }
        }

        public static EnvironmentVariables GetInstance(ILambdaContext context)
        {
            if (FormatValue.IsNull(context))
            {
                return new EnvironmentVariables(null);
            }
            else
            {
                if (FormatValue.IsNull(_instance))
                {
                    _instance = new EnvironmentVariables(context);
                }
                else
                {
                    if (FormatValue.NotEqual(context.InvokedFunctionArn, _instance.Context.InvokedFunctionArn))
                    {
                        _instance = new EnvironmentVariables(context);
                    }
                }
            }

            return _instance;
        }

        public string GetEnvironmentVariable(string variableName, string defaultValue)
        {
            // Read environment variable set in the lambda function deployment json.  
            string variableValue = Environment.GetEnvironmentVariable(variableName);
            if (FormatValue.EmptyValue(variableValue))
            {
                variableValue = defaultValue;
            }

            return variableValue;
        }
    }
}
