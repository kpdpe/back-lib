using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Organization.Model
{
    public class GetLocationResponse : LambdaResponse
    {
        [JsonProperty("location")]
        public OrganizationLocation Location { get; set; } = new OrganizationLocation();
    }
}
