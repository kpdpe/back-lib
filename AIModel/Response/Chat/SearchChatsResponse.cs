using Newtonsoft.Json;
using ScanPay.AI.Model;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public class SearchChatsResponse: LambdaResponse
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("items")]
        public List<SearchChatsItem> Items { get; set; } = new List<SearchChatsItem>();

        [JsonProperty("next_cursor_epoch_ms")]
        public long? NextCursorEpochMs { get; set; } = null;
    }
}
