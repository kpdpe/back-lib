using System;
using System.Collections.Generic;
using System.Text;

using Amazon;
using Amazon.Athena;
using Amazon.Lambda.Core;
using Amazon.Runtime;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.DataStoreModel.Model
{
    public class AthenaClient: QueryClient
    {
        private AmazonAthenaClient _instance = null;

        protected AthenaClient(ILambdaContext context)
            : base(context)
        {
        }

        public AthenaClient(string region, string accessKey, string accessSecret, string database, string outputLocation, ILambdaContext context)
            : base(region, accessKey, accessSecret, database, outputLocation, context)
        {
        }

        public AmazonAthenaClient Instance
        {
            get
            {
                if (FormatValue.IsNull(_instance))
                {
                    var athenaConfig = new AmazonAthenaConfig
                    {
                        RegionEndpoint = GetRegionEndpoint()
                    };

                    _instance = new AmazonAthenaClient(GetAWSCredentials(), athenaConfig);
                }
                
                return _instance;
            }
        }

        public override string GetClientType() { return DataSourceType.TypeToString(DataSourceType.Type.Athena); }
    }
}
