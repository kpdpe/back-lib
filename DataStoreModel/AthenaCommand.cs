using Amazon.Athena;
using Amazon.Athena.Model;
using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataStoreModel.Model
{
    public class AthenaCommand : DatasourceCommand
    {
        protected QueryClient _client = null;

        protected AthenaCommand(QueryClient client, ILambdaContext context)
            : base(context)
        {
            _client = client;
        }

        public AthenaCommand(QueryClient client, string sqlStatement, ILambdaContext context)
            : base(sqlStatement, context) 
        {
            _client = client;
        }

        protected override async Task<CommandResult> DoExecuteAsync()
        {
            QueryExecutionContext context = new QueryExecutionContext()
            {
                Database = _client.Database
            };

            ResultConfiguration output = new ResultConfiguration()
            {
                OutputLocation = _client.OutputLocation
            };

            StartQueryExecutionRequest request = new StartQueryExecutionRequest()
            {
                QueryString = Statement,
                QueryExecutionContext = context,
                ResultConfiguration = output
            };

            CommandResult result = null;
            try
            {
                if (!_client.IsAthena)
                {
                    throw ResponseStatusFactory.BadRequest($"Not an Athena client!");
                }

                AmazonAthenaClient client = ((AthenaClient)_client).Instance;
                if (FormatValue.NotNull(client))
                {
                    StartQueryExecutionResponse response = await client.StartQueryExecutionAsync(request);

                    if (FormatValue.NotNull(response))
                    {
                        List<Dictionary<string, object>> items = await GetQueryResult(client, response.QueryExecutionId);
                        result = new CommandResult(items, _context);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogLine($"SqlCommand::DoExecute - error {ex.Message}", _context);
            }

            return result;
        }

        protected async Task<List<Dictionary<string, object>>> GetQueryResult(IAmazonAthena client, string id)
        {
            List<Dictionary<string, object>> items = new List<Dictionary<string, object>>();
            GetQueryExecutionResponse results = null;

            QueryExecution query = null;
            
            //Declare query execution request object
            GetQueryExecutionRequest request = new GetQueryExecutionRequest()
            {
                QueryExecutionId = id
            };
            
            // Poll API to determine when the query completed
            do
            {
                try
                {
                    results = await client.GetQueryExecutionAsync(request);
                    query = results.QueryExecution;

                    await Task.Delay(500); 
                    //await Task.Delay(5000); 
                }
                catch (InvalidRequestException ex)
                {
                    Logger.LogLine($"AthenaCommand::GetQueryResult error - {ex.Message}", _context);
                }

            } while (query.Status.State == "RUNNING" || query.Status.State == "QUEUED");

            // Declare query results request object
            GetQueryResultsRequest resReq = new GetQueryResultsRequest()
            {
                QueryExecutionId = id,
                MaxResults = 10
            };

            GetQueryResultsResponse response = null;

            // Page through results and request additional pages if available
            do
            {
                response = await client.GetQueryResultsAsync(resReq);

                // Loop over result set and create a dictionary with column name for key and data for value
                foreach (Row row in response.ResultSet.Rows)
                {
                    Dictionary<string, object> dict = new Dictionary<string, object>();
                    for (var i = 0; i < response.ResultSet.ResultSetMetadata.ColumnInfo.Count; i++)
                    {
                        dict.Add(response.ResultSet.ResultSetMetadata.ColumnInfo[i].Name, row.Data[i].VarCharValue);
                    }
                    
                    items.Add(dict);
                }

                if (FormatValue.NotNull(response.NextToken))
                {
                    resReq.NextToken = response.NextToken;
                }
            } while (FormatValue.NotNull(response.NextToken));

            // Return List of dictionary per row containing column name and value
            return items;
        }
    }
}