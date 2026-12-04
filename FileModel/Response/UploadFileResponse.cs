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
    public class UploadFileResponse : LambdaResponse
    {
        [JsonProperty("file_attributes")]
        public FileAttributes Attributes { get; set; } = null;
    }
}
