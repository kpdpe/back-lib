using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public class UpdateEmailPayload
    {
        // QUERY: select * from transactionreport where campaign = ‘campaign name’ and organizationId = ''

        // org or ind ID
        [JsonProperty("owner_id")]
        public string OwnerID { get; set; } = DefaultValue.EMPTY_STRING;

        // camp or offering id
        [JsonProperty("source_id")]
        public string SourceID { get; set; } = DefaultValue.EMPTY_STRING;

        // General Fund or campaign name
        [JsonProperty("source_name")]
        public string SourceName { get; set; } = "General Fund";

        // donate or offering
        [JsonProperty("source_type")]
        public string SourceType { get; set; } = DefaultValue.EMPTY_STRING;

        // use to get update notes
        [JsonProperty("update_id")]
        public string UpdateID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
