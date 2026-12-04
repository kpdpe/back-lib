using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model
{
    public class AddContactDocumentResponse : LambdaResponse
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("document_id")]
        public string DocumentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("presigned_url")]
        public string PresignedUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bucket")]
        public string Bucket { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bucket_key")]
        public string BucketKey { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
