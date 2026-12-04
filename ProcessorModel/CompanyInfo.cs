using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Processor.Model
{
    public class CompanyInfo
    {
        [JsonProperty("address")]
        public Address Address{ get; set; } = null;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone")]
        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("url")]
        public string Url { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ein")]
        public string EIN { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country")]
        public string Country { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("care_ofs")]
        public List<CareOf> CareOfs { get; set; } = new List<CareOf>();
    }
}
