using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TinyUrl
    {
        [JsonProperty("short_code")]
        public string ShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("url")]
        public string Url { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("url_type")]
        public string UrlType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("url_typeid")]
        public string UrlTypeID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
