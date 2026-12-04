using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.File.Model
{
    public class Headers
    {
        [JsonProperty("Content-Type")]
        public string ContentType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("Content-Disposition")]
        public string ContentDisposition { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class PdfPayload
    {
        [JsonProperty("bytes")]
        public byte[] Bytes { get; set; } = null;
    }


    public class HtmlToPDFResponse : LambdaResponse
    {
        [JsonProperty("bucket")]
        public string Bucket { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("key")]
        public string Key { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("content_type")]
        public string ContentType { get; set; } =
            "application/pdf";

        [JsonProperty("content_length")]
        public long ContentLength { get; set; }

        [JsonProperty("e_tag")]
        public string? ETag { get; set; }

        [JsonProperty("s3_uri")]
        public string S3Uri =>
            $"s3://{Bucket}/{Key}";
    }
}
