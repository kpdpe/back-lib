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
    public class IndividualInfo
    {
        [JsonProperty("address")]
        public Address Address { get; set; } = null;

        [JsonProperty("dob")]
        public DOB DOB { get; set; } = null;

        [JsonProperty("account")]
        public string Account { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone")]
        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("first_name")]
        public string Firstname { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_name")]
        public string Lastname { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("gender")]
        public string Gender { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
