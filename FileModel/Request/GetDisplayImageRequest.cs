using Newtonsoft.Json;
using ScanPay.DataModel.Model.Data;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.File.Model
{
    public class GetDisplayImageRequest: GetImageRequest
    {
        [JsonProperty("image_type_id")]
        public string TypeID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
