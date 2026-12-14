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
    public class GetEmailTemplatesRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("metadata_only")]
        public bool MetadataOnly { get; set; }

        [JsonProperty("template_kind")]
        public string TemplateKind { get; set; } = "";
        [JsonProperty("template_scope")]
        public string TemplateScope { get; set; } = "";

        [JsonProperty("email_type")]
        public string EmailType { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
