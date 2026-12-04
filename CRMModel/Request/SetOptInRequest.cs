using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;

namespace ScanPay.CRM.Model
{
    public class SetOptInRequest : LambdaRequest
    {
        // id of the nonprofit
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_id")]
        public string ContactID { get; set; } = DefaultValue.EMPTY_STRING;

        // type = email, mail or phone
        [JsonProperty("opt_in_type")]
        public string Type { get; set; } = OptInType.TypeToString(OptInType.Type.Email);

        [JsonProperty("opt_in")]
        public bool OptIn { get; set; } = false;
    }
}
