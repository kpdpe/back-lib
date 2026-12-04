using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ScanPay.File.Model
{
    public class UploadImageRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // base64 string for the image
        [JsonProperty("image")]
        public string Image { get; set; } = DefaultValue.EMPTY_STRING;

        // stream of the image
        [JsonProperty("image_stream")]
        public Stream ImageStream { get; set; } = null;

        // uri for the image - if use, will move image instead of upload.
        [JsonProperty("image_uri")]
        public string ImageUri { get; set; } = DefaultValue.EMPTY_STRING;

        // if type = project, TypeID = ProjectID
        [JsonProperty("type_id")]
        public string TypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = ImageType.TypeToString(ImageType.Type.NA);

        [JsonProperty("image_ext")]
        public string ImageFileExt { get; set; } = FileTypes.TypeToString( FileTypes.Type.PngImage);
    }
}
