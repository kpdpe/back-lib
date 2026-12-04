using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.File.Model
{
    public class GetDocumentRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("document_id")]
        public string DocumentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = DocumentType.TypeToString(DocumentType.Type.NA);

        [JsonProperty("type_id")]
        public string TypeID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
