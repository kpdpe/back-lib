using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class VerifyAccountRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("business_name")]
        public string BusinessName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("business_ein")]
        public string BusinessEIN { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("first_name")]
        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_name")]
        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_four_ssn")]
        public string LastFourSSN { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("dob")]
        public string DOB { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("address")]
        public Address Address { get; set; } = new Address();

        //!TODO: need to get IP of the requestor and pass it along.
        [JsonProperty("ip_address")]
        public string IpAddress { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
