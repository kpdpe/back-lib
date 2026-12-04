using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.DataModel.Model
{
    public class GetCampaignDashboardInfoRequest: LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_type")]
        public string Type { get; set; } = AccountType.TypeToString(AccountType.Type.Organization);

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode_id")]
        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ein")]
        public string EIN { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
