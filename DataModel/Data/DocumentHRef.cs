using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class DocumentHRef
    {
        [JsonProperty("document_id")]
        public string DocumentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("document_url")]
        public string DocumentUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("docuemnt_path")]
        public string DocumentPath { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
