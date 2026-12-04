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
    public class CreateEmailTemplateHtmlResponse : LambdaResponse
    {
        [JsonProperty("action_html")]
        public string ActionHtml { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("template_html")]
        public string TemplateHtml { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
