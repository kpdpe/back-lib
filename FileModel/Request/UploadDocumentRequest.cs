using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ScanPay.File.Model
{
    public class UploadDocumentRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("file_path")]
        public string FilePath { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("file_content")]
        public string FileContent { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("file_stream")]
        public Stream FileStream { get; set; } = null;

        // if type = project, TypeID = ProjectID
        [JsonProperty("type_id")]
        public string TypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = DocumentType.TypeToString(DocumentType.Type.NA);
    }
}
