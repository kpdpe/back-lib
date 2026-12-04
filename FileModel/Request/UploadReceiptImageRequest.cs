using Newtonsoft.Json;
using ScanPay.DataModel.Model.Data;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.File.Model
{
    public class UploadReceiptImageRequest : UploadImageRequest
    {
        [JsonProperty("image_type")]
        public string Type { get; set; } = ImageType.TypeToString(ImageType.Type.Receipt);
    }
}
