using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Organization.Model
{
    public class UpdateOrganizationResponse : LambdaResponse
    {
        [JsonProperty("organization_profile")]
        public OrganizationProfile OrganizationProfile { get; set; } = null;
    }
}
