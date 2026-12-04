using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("ScanSignIn")]
    public class ScanSignInDb
    {
        [PrimaryKey]
        // ScanSignInID = QRCodeID -> Embeded in QRCode for scanning.
        public string ScanSignInID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string Token { get; set; } = DefaultValue.EMPTY_STRING;

        public string CountryCode { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
