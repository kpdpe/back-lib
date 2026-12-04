using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataStoreModel.Model
{
    public class MySQLClient: RDSClient
    {
        public MySQLClient(ILambdaContext context)
            : base(context)
        {
        }

        public MySQLClient(string host, string username, string password, string database, long port, ILambdaContext context)
         : base(host, username, password, database, port, context)
        {
        }

        public CommandResult Execute(DatasourceCommand command)
        {
            return null;
        }

        public override string GetClientType() { return DataSourceType.TypeToString(DataSourceType.Type.MySql); }
    }
}
