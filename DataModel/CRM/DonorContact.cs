using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DonorContact
    {
        [JsonProperty("email_deliverability")]
        public EmailSendEligibilityResult EmailDeliverability { get; set; }

        [JsonProperty("contact_id")]
        public string DonorContactID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // id of the donor on giveanywhere platform
        [JsonProperty("user_id")]
        public string UserID { get; set; } = DefaultValue.EMPTY_STRING;

        // last contact date
        [JsonProperty("last_contact_date")]
        public DateTime LastContactDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("dob")]
        public DateTime? DOB { get; set; } = null;

        [JsonProperty("first_name")]
        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_name")]
        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone")]
        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("address_line_1")]
        public string AddressLine1 { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("address_line_2")]
        public string AddressLine2 { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("city")]
        public string City { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("state")]
        public string State { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("postal_code")]
        public string PostalCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country")]
        public string Country { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("gender")]
        public string Gender { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("marrital_status")]
        public string MaritalStatus { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("preferred_contact")]
        public string PreferredContactMethod { get; set; } = DefaultValue.EMPTY_STRING;  // email, phone, mail

        [JsonProperty("email_optin")]
        public bool? EmailOptIn { get; set; } = true;

        [JsonProperty("phone_optin")]
        public bool? PhoneOptIn { get; set; } = true;

        [JsonProperty("mail_optin")]
        public bool? MailOptIn { get; set; } = null;

        [JsonProperty("sms_optin")]
        public bool? SMSOptIn { get; set; } = null;

        [JsonProperty("contact_type")]
        public string ContactType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_owner")]
        public string ContactOwner { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime? CreateDate { get; set; } = null;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_reason")]
        public string StatusReason { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_delivery_status")]
        public string EmailDeliveryStatus { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("require_action")]
        public string RequireAction { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // reference to the group contact table
        [JsonProperty("group_contact_id")]
        public string  DonorGroupContactID = DefaultValue.EMPTY_STRING;

        [JsonProperty("group_ids")]
        public List<string>? GroupIDs { get; set; } = null;

        [JsonProperty("professional_profile")]
        public ProfessionalProfile? ProfessionalProfile { get; set; } = null;

        [JsonProperty("runway")]
        public string Runway = DefaultValue.EMPTY_STRING;

        [JsonProperty("social_handle")]
        public string SocialHandle = DefaultValue.EMPTY_STRING;

        [JsonProperty("is_active")]
        public bool IsActive { get; set; } = true;

        [JsonProperty("is_archived")]
        public bool IsArchived { get; set; } = false;

        [JsonProperty("is_suppressed")]
        public bool IsSuppressed { get; set; } = false;

        [JsonProperty("is_subscribed")]
        public bool IsSubscribed { get; set; } = false;

        [JsonProperty("is_organization")]
        public bool IsOrganization { get; set; } = false;
    }
}
