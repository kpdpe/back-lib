using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.File.Model
{
    public class GetDocumentsRequest : LambdaRequest
    {

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type_id")]
        public string TypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = DocumentType.TypeToString(DocumentType.Type.NA);

        // batch starts with 1
        [JsonProperty("batch_index")]
        public int BatchIndex { get; set; } = 1;

        // batch size = 0 -> ALL
        [JsonProperty("batch_size")]
        public int BatchSize { get; set; } = 0;
    }
}
