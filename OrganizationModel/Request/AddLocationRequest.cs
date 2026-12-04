using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;


namespace ScanPay.Organization.Model
{
    public class AddLocationRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        
        [JsonProperty("location")]
        public OrganizationLocation LocationInfo { get; set; } = new OrganizationLocation();
    }
}
