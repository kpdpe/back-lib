using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class UpdateOrganizationSettingsRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_settings")]
        public OrganizationSettings OrganizationSettings { get; set; } = new OrganizationSettings();
    }
}
