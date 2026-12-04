using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.File.Model
{
    public class GetImageRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_id")]
        public string ImageID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = ImageType.TypeToString(ImageType.Type.NA);

        [JsonProperty("type_id")]
        public string TypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("size")]
        public string Size { get; set; } = SizeType.TypeToString(SizeType.Type.Small);
    }
}
