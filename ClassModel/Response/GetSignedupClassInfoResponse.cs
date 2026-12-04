using Newtonsoft.Json;
using ScanPay.DataModel.Model;

namespace ScanPay.Class.Model
{
    public class GetSignedupClassInfoResponse
    {
        [JsonProperty("order")]
        public SignupOrder Order { get; set; } = null;
    }
}
