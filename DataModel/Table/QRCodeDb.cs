using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("QRCode")]
    public class QRCodeDb
    {
        [PrimaryKey]
        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // embedded data for the qrcode
        public string Data { get; set; } = DefaultValue.EMPTY_STRING;

        // type of qrcode
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        // image id 
        public string ImageID { get; set; } = DefaultValue.EMPTY_STRING;

        // source reference id -- account/organization id
        public string SourceID { get; set; } = DefaultValue.EMPTY_STRING;

        // source reference type -- user / organization / location
        public string SourceType { get; set; } = DefaultValue.EMPTY_STRING;

        // S3Path
        public string S3Path { get; set; } = DefaultValue.EMPTY_STRING;

        // Url
        public string Url { get; set; } = DefaultValue.EMPTY_STRING;


        // RGB HEX
        public string Color { get; set; } = DefaultValue.EMPTY_STRING;

        // width of the qrcode
        public int Width { get; set; } = 0;

        // height of the qrcode
        public int Height { get; set; } = 0;

        public string SponsorMessage { get; set; } = DefaultValue.EMPTY_STRING;

        public string SponsorUsername { get; set; } = DefaultValue.EMPTY_STRING;

        public string SponsorAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
