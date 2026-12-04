using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class GetRegionByPhoneRequest : LambdaRequest
    {
        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = "";
    }
}
