using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("SignIn")]
    public class SignInDb
    {
        [PrimaryKey]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime SignedIn { get; set; }

        public DateTime LastSignedIn { get; set; }

        public string SocialLogin { get; set; } = DefaultValue.EMPTY_STRING;

        public string FirstName { get; set; }  = DefaultValue.EMPTY_STRING;

        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public string DeviceInfo { get; set; } = DefaultValue.EMPTY_STRING;

        public string CountryCode { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
