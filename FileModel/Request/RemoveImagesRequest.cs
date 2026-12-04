using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.File.Model
{
    public class RemoveImagesRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign.,,,etc. 
        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        // ID for a project, campaign,..., etc - removes all images 
        [JsonProperty("type_id")]
        public string TypeID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
