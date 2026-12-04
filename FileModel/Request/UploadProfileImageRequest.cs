using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.DataModel.Model.Data;

namespace ScanPay.File.Model
{
    public class UploadProfileImageRequest: UploadImageRequest
    {
        [JsonProperty("image_type")]
        public string Type { get; set; } = ImageType.TypeToString(ImageType.Type.Profile);
    }
}
