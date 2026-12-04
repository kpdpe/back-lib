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
    public class GetFileResponse : LambdaResponse
    {
        [JsonProperty("file_attributes")]
        public FileAttributes Attributes { get; set; } = null;

        [JsonProperty("content")]
        public string Content { get; set; } = "";

        [JsonProperty("file_exists")]
        public bool FileExists { get; set; } = false;
    }
}
