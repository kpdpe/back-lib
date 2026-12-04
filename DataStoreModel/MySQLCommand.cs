using Amazon.Lambda.Core;
using MySql.Data.MySqlClient;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataStoreModel.Model
{
    public class MySQLCommand : DatasourceCommand
    {
        protected RDSClient _client = null;

        protected MySQLCommand(RDSClient client, ILambdaContext context)
            : base(context)
        {
            _client = client;
        }

        public MySQLCommand(RDSClient client, string sqlStatement, ILambdaContext context)
            : base (sqlStatement, context)
        {
            _client = client;
        }

        protected override async Task<CommandResult> DoExecuteAsync()
        {
            CommandResult resultSet = new CommandResult(_context);
            try
            {
                // make sure it's a postgres client
                if (!_client.IsMySql)
                {
                    throw ResponseStatusFactory.Failed("Not a MySql client!");
                }

                string connectionString = await _client.GetConnectionStringAsync();
                if (FormatValue.NotEmptyValue(connectionString))
                {
                    // Create a connection to the Postgres database
                    using (var conn = new MySqlConnection(connectionString))
                    {
                        if (FormatValue.NotEmptyValue(Statement))
                        {
                            // Open the connection
                            conn.Open();

                            // Create a command to execute the SQL query
                            using (var cmd = new MySqlCommand(Statement, conn))
                            {
                                // Execute the SQL query and read the results
                                using (var reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        Dictionary<string, object> columnValues = new Dictionary<string, object>();

                                        // Get the number of columns in the current row
                                        int columnCount = reader.FieldCount;
                                        // Iterate through each column
                                        for (int i = 0; i < columnCount; i++)
                                        {
                                            // Get column name and value
                                            string columnName = reader.GetName(i);  // Column name
                                            object columnValue = reader.GetValue(i); // Column value

                                            columnValues.Add(columnName, columnValue);
                                        }

                                        resultSet.Items.Add(columnValues);
                                        columnValues.Clear();
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("MySqlCommand::DoExecuteAsync", ex.Message, _context);
                throw;
            }

            return resultSet;
        }
    }
}
