using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class OrganizationInfo
    {
        [JsonProperty("account")]
        public AccountInfo? AccountInfo { get; set; } = null;

        [JsonProperty("location")]
        public OrganizationLocation? LocationInfo { get; set; } = null;

        [JsonProperty("organization_id")]
        public string ID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("industry")]
        public string Industry { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("website_url")]
        public string WebsiteUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("business_type")]
        public string BusinessType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("business_category")]
        public string BusinessCategory { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("display_name")]
        public string DisplayName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("logo_url")]
        public string LogoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode_url")]
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ein")]
        public string EIN { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ein_formatted")]
        public string EINFormatted { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tagline")]
        public string Tagline { get; set; } = "Making a difference in our community.";

        [JsonProperty("keywords")]
        public List<string>? Keywords { get; set; } = null;

        [JsonProperty("coverage_areas")]
        public List<CoverageArea>? CoverageAreas { get; set; } = null;

        [JsonProperty("careofs")]
        public List<CareOf>? CareOfs { get; set; }= null;

        [JsonProperty("charity_id")]
        public string CharityID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("onboarded")]
        public bool Onboarded { get; set; } = false;

        [JsonProperty("contact_qrcode_url")]
        public string ContactQRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tax_exempt_verification_failed")]
        public bool TaxExemptVerificationFailed { get; set; } = false;
    }
}
