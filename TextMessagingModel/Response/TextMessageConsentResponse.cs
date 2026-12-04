using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.TextMessaging.Model
{
    public class TextMessageConsentResponse :
        LambdaResponse
    {
        [JsonProperty("consent")]
        public TextMessageConsentDb? Consent { get; set; }
    }
}
