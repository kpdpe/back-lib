using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.PromoCode.Model
{
    public class ActivatePromoCodeBenefitRequest : LambdaRequest
    {
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; }
        [JsonProperty("promo_code_id")]
        public string PromoCodeID { get; set; }
    }
}
