using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.Event.Model
{
    public class GetEventsResponse : LambdaResponse
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("events")]
        public List<DataModel.Model.Event> TicketEvents { get; set; } = new List<DataModel.Model.Event>();
    }
}
