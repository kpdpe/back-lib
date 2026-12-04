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
    public class RemoveFileRequest : LambdaRequest
    {
        [JsonProperty("bucket")]
        public string Bucket { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("key")]
        public string Key { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
