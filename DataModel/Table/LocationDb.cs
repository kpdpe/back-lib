using System;
using System.Collections.Generic;
using System.Text;

using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;

namespace ScanPay.DataModel.Model
{
    [Alias("Location")]
    public class LocationDb
    {
        [PrimaryKey]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string GroupAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public int LocationNumber { get; set; } = 0;

        public string LocationName { get; set; } = DefaultValue.EMPTY_STRING;

        public string PhoneNumber { get; set; } = DefaultValue.EMPTY_STRING;

        public Address Address { get; set; } = new Address();

        public string City { get; set; } = DefaultValue.EMPTY_STRING;

        public string State { get; set; } = DefaultValue.EMPTY_STRING;

        public string PostalCode { get; set; } = DefaultValue.EMPTY_STRING;

        public string Country { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string BusinessType { get; set; } = DefaultValue.EMPTY_STRING;

        public string BusinessCategory { get; set; } = DefaultValue.EMPTY_STRING;

        public string WebsiteUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        public double Latitude { get; set; } = 0.0;

        public double Longitude { get; set; } = 0.0;

        public string GeoCode { get; set; } = DefaultValue.EMPTY_STRING;

        public string TimeZone { get; set; } = DefaultValue.EMPTY_STRING;

        public string POSID { get; set; } = DefaultValue.EMPTY_STRING;

        public string POSName { get; set; } = DefaultValue.EMPTY_STRING;

        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
