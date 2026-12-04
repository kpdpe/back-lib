using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class Favorite
    {
        [JsonProperty("id")]
        public string ID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_address")]
        public string Address { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("url")]
        public string Url { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone_number")]
        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
