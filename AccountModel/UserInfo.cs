using System;
using System.Collections.Generic;
using System.Text;

using Newtonsoft.Json;
using ScanPay.Account.Model;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Account.Model
{
    public class UserInfo
    {
        public UserInfo()
            : base()
        {
            Address = new Address();
            FirstName = "";
            LastName = "";
            DOB = DateTime.MinValue;
        }

        public UserInfo(Address address, string firstName, string lastName, DateTime? dob)
            : base()
        {
            Address = address;
            FirstName = firstName;
            LastName = lastName;
            DOB = dob;
        }

        [JsonProperty("dob")]
        public DateTime? DOB { get; set; } = null;

        [JsonProperty("first_name")]
        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_name")]
        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("address")]
        public Address Address { get; set; } = new Address();
    }
}
