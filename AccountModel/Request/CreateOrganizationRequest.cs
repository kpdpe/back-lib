using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Queue.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class CreateOrganizationRequest: CreateAccountBaseRequest
    {
        [JsonProperty("ein")]
        public string EIN { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ein_formatted")]
        public string EINFormatted { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("industry")]
        public string Industry { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("website_url")]
        public string WebsiteUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("logo_url")]
        public string LogoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tagline")]
        public string TagLine { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("address")]
        public Address Address { get; set; } = null;

        [JsonProperty("careof")]
        public CareOf CareOf { get; set; } = null;

        [JsonProperty("keywords")]
        public List<string> Keywords = null;

        [JsonProperty("coverage_areas")]
        public List<string> CoverageAreas = null;

        [JsonProperty("charity_id")]
        public string CharityID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
