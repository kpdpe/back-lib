using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class GetOrganizationResponse : LambdaResponse
    {
        [JsonProperty("organization_summary")]
        public OrganizationSummary Summary { get; set; } = new OrganizationSummary();
    }
}
