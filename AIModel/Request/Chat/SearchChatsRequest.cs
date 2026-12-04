using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public class SearchChatsRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("query")]
        public string Query { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("chat_type")]
        public string? ChatType { get; set; } = null;

        [JsonProperty("limit")]
        public int Limit { get; set; } = 25;

        [JsonProperty("recent_window")]
        public int RecentWindow { get; set; } = 400;

        [JsonProperty("cursor_epoch_ms")]
        public long? CursorEpochMs = null;
    }
}
