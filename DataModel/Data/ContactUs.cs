using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ContactUs
    {
        [JsonProperty("contact_id")]
        public string ContactID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("username")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone")]
        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("appname")]
        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("first_name")]
        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_name")]
        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("job_title")]
        public string JobTitle { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("company_name")]
        public string CompanyName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_type")]
        public string OrganizationType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("about_organization")]
        public string AboutOrganization { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("website")]
        public string Website { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("linkedin_profile")]
        public string LinkedInProfile { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country")]
        public string Country { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("state")]
        public string State { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
