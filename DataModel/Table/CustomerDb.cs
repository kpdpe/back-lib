using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("Customer")]
    public class CustomerDb
    {
        [PrimaryKey]
        public string PlatformCustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        // non-empty = internal / empty = external donor 
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        // all lower-case
        public string EmailNormalized { get; set; } = DefaultValue.EMPTY_STRING;

        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public Dictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>();

        public string RecordType { get; set; } = DefaultValue.EMPTY_STRING; // CustomerProfile or CustomerIdentity

        public string IdentityPlatformCustomerID { get; set; } = DefaultValue.EMPTY_STRING; // only for identity row

        public string CustomerIdentityKey { get; set; } = DefaultValue.EMPTY_STRING; // optional but useful
    }
}
