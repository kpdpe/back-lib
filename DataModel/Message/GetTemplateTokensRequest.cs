using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class GetTemplateTokensRequest: LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("template_id")]
        public string TemplateID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("template_name")]
        public string TemplateName { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
