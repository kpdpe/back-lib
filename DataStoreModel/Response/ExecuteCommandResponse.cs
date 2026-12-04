using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataStoreModel.Model
{
    public class ExecuteCommandResponse : LambdaResponse
    {
        [JsonProperty("execution_status")]
        public string ExecutionStatus { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Running);

        [JsonProperty("status_message")]
        public string StatusMessage { get; set; } = DefaultValue.EMPTY_STRING;
        
        [JsonProperty("data_set")]
        public List<Dictionary<string, object>> DataSet { get; set; } = new List<Dictionary<string, object>>();
    }
}
