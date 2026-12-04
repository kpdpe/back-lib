using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.File.Model
{
    public class GetDisplayImagePathsResponse
    {
        [JsonProperty("bucket_name")]
        public string BucketName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bucket_path")]
        public string BucketPath { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("display_image_files")]
        public List<string> DisplayImagFiles{ get; set; } = new List<string>();
    }
}
