using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model
{
    public class VerifyEmailIndentityRequest : LambdaRequest
    {
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // base64 signature image
        [JsonProperty("signature")]
        public string Signature { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_info")]
        public CRMEmailAddress EmailInfo { get; set; } = null;
    }
}
