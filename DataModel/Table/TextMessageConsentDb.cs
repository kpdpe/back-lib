using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("TextMessageConsent")]
    public class TextMessageConsentDb
    {
        public string AppName { get; set; } = "";
        public string Runway { get; set; } = "";

        [PrimaryKey]
        public string ConsentID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string ContactID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string PhoneNumber { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string Status { get; set; } =
            TextMessageConsentStatus.OptedOut;

        public string Source { get; set; } =
            DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } =
            DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } =
            DefaultValue.UtcNow();
    }
}
