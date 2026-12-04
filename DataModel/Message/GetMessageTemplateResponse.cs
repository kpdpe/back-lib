using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class GetMessageTemplateResponse: LambdaResponse
    {
        [JsonProperty("template_id")]
        public string TemplateID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("content")]
        public string Content { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tokens")]
        public List<string> Tokens  { get; set; } = new List<string>();
    }
}
