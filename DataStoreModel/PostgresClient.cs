using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace ScanPay.DataStoreModel.Model
{
    public class PostgresClient : RDSClient
    {
        public PostgresClient(ILambdaContext context)
            : base(context)
        {
        }

        public PostgresClient(string host, string username, string password, string database, long port, ILambdaContext context)
         : base(host, username, password, database, port, context)
        {
        }

        public CommandResult Execute(DatasourceCommand command)
        {
            return null;
        }

        public override string GetClientType() { return DataSourceType.TypeToString(DataSourceType.Type.Postgres); }
    }
}
