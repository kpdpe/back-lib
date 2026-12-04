using Newtonsoft.Json;
using ScanPay.DataModel.Model.Data;
using ScanPay.Utility.Model;

namespace ScanPay.File.Model
{
    public class GetReceiptImageRequest: GetImageRequest
    {
        [JsonProperty("image_type_id")]
        public string TypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_type")]
        public string Type { get; set; } = ImageType.TypeToString(ImageType.Type.Receipt);
    }
}
