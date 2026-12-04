using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public class CareOf
    {
        [JsonProperty("first_name")]
        public string Firstname { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_name")]
        public string Lastname { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("address")]
        public Address Address { get; set; } = null;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
