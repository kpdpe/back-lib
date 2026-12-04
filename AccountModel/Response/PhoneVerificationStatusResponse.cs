using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class PhoneVerificationStatusResponse : LambdaResponse
    {
        [JsonProperty("verified")]
        public bool Verified { get; set; } = false;

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = "";
    }
}
