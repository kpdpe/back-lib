using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataStoreModel.Model
{
    public abstract class DatasourceCommand: BaseLambdaClass, ICommand 
    {
        // Force explicit call to constructor
        protected DatasourceCommand(ILambdaContext context)
            : base(context)
        {
        }

        public DatasourceCommand(string sqlStatement, ILambdaContext context)
            : base(context)
        {
            Statement = sqlStatement;
        }

        public string Statement { get; set; } = "";

        protected abstract Task<CommandResult> DoExecuteAsync();

        public Task<CommandResult> ExecuteAsync(string sqlStatement = "")
        {
            if (FormatValue.NotEmptyValue(sqlStatement))
            {
                Statement = sqlStatement;
            }

            if (FormatValue.EmptyValue(Statement))
            {
                throw ResponseStatusFactory.BadRequest("Please specify a query statement!");
            }

            return DoExecuteAsync();
        }

        public static DatasourceCommand Create(DataClient client, string sqlStatement, ILambdaContext context)
        {
            DatasourceCommand command = null;
            if (FormatValue.NotNull(client))
            {
                switch (DataSourceType.StringToType(client.GetClientType()))
                {
                    case DataSourceType.Type.Athena:
                        command = new AthenaCommand((AthenaClient) client, sqlStatement, context);
                        break;

                    case DataSourceType.Type.MySql:
                        command = new MySQLCommand((RDSClient)client, sqlStatement, context);
                        break;

                    case DataSourceType.Type.Postgres:
                        command = new PostgresCommand((RDSClient)client, sqlStatement, context);
                        break;

                    default:
                        throw ResponseStatusFactory.BadRequest("Database type is not supported!");
                }
            }

            return command;
        }
    }
}
