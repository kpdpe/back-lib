using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataStoreModel.Model
{
    public class ExecuteCommandRequest : LambdaRequest
    {
        // conduit for front end
        [JsonProperty("sql_command_id")]
        public string SQLCommandID  { get; set; } = DefaultValue.EMPTY_STRING;

        // token-value replacement
        [JsonProperty("token_values")]
        public Dictionary<string, object> TokenValues { get; set; } = new Dictionary<string, object>();

        // behind api suport
        // token-value replacement
        [JsonProperty("data_source")]
        public string DataSource { get; set; } = DataSourceType.TypeToString(DataSourceType.Type.Postgres);

        // raw sql
        [JsonProperty("sql_statement")]
        public string SQLStatement { get; set; } = DefaultValue.EMPTY_STRING;

        // token-value replacement
        [JsonProperty("execution_key")]
        public string ExecutionKey { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
