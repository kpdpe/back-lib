using Newtonsoft.Json;
using ScanPay.DataModel.Model.Data;
using ScanPay.Utility.Model;

namespace ScanPay.File.Model
{
    public class UploadProjectImageRequest: UploadImageRequest
    {
        [JsonProperty("image_type")]
        public string Type { get; set; } = ImageType.TypeToString(ImageType.Type.Project);
    }
}
