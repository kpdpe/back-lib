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
    public class UploadContactFileResponse : LambdaResponse
    {
        [JsonProperty("import_file_url")]
        public string ImportFileUrl { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
