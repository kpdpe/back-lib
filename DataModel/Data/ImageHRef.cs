using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class ImageHRef
    {
        [JsonProperty("image_id")]
        public string ImageID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_path")]
        public string ImagePath { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
