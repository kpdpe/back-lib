using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.File.Model
{
    public class UploadFileRequest : LambdaRequest
    {
        [JsonProperty("bucket")]
        public string Bucket { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("key")]
        public string Key { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("file_content")]
        public string FileContent { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("file_stream")]
        public Stream FileStream { get; set; } = null;
    }
}
