using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public class ImportOrganizationPayloadData
    {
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

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ein")]
        public string EIN { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ein_formatted")]
        public string EINFormatted { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("keywords")]
        public List<string> Keywords = null;

        [JsonProperty("coverage_areas")]
        public List<CoverageArea>CoverageAreas = null;

        [JsonProperty("careofs")]
        public List<CareOf> CareOfs = null;

        [JsonProperty("charity_id")]
        public string CharityID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
