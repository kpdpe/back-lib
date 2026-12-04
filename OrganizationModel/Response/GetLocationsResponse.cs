using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.Organization.Model
{
    public class GetLocationsResponse : LambdaResponse
    {
        [JsonProperty("locations")]
        public List<OrganizationLocation> Locations { get; set; } = new List<OrganizationLocation>();
    }
}
