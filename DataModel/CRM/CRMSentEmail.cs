using ScanPay.Utility.Model.AWS;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class CRMSentEmail
    {
        [JsonProperty("recipient_summary")]
        public RecipientSummary? RecipientSummary { get; set; }
        [JsonProperty("failed_count")]
        public long FailedCount { get; set; }

        [JsonProperty("sent_email_id")]
        public string SentEmailID { get; set; } = DefaultValue.EMPTY_STRING;

        // timestamp when email is sent
        [JsonProperty("sent_timestamp")]
        public DateTime SentTimeStamp { get; set; } = DefaultValue.UtcNow();

        // id of the organization
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // adhoc, schedyle and trigger
        [JsonProperty("email_type")]
        public string EmailType { get; set; } = DataModel.Model.EmailType.TypeToString(Model.EmailType.Type.NA);

        [JsonProperty("email_type_id")]
        public string EmailTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // na=individual, managed=created by nonprofit, segmented=platform defined, all=all contacts in the organization
        [JsonProperty("group_type")]
        public string GroupType { get; set; } = DonorGroupType.TypeToString(DonorGroupType.Type.NA);

        // can only group by group type to avoid delivering multiple emails to the same contact.  NO mixing group types in group ids
        [JsonProperty("group_ids")]
        public List<string> GroupIDs { get; set; } = new List<string>();

        [JsonProperty("group_names")]
        public List<string> GroupNames { get; set; } = new List<string>();

        // individual donor contact id
        [JsonProperty("contact_id")]
        public string ContactID { get; set; } = DefaultValue.EMPTY_STRING;

        // from email address id
        [JsonProperty("from_email_address_id")]
        public string FromEmailAddressID { get; set; } = DefaultValue.EMPTY_STRING;

        // from email address
        [JsonProperty("from_email_address")]
        public string FromEmailAddress { get; set; } = DefaultValue.EMPTY_STRING;

        // Subject
        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        // number of emails sent - has to be at least 1
        [JsonProperty("sent_emails")]
        public long SentEmails { get; set; } = 1;

        // emails delivered from send
        [JsonProperty("delivered_emails")]
        public long DeliveredEmails { get; set; } = 0;

        // emails bounced from send
        [JsonProperty("bounced_emails")]
        public long BouncedEmails { get; set; } = 0;

        // emails bounced from send
        [JsonProperty("opened_emails")]
        public long OpenedEmails { get; set; } = 0;

        // month of delivery - yyyy-mm... support monthly count for subscription support
        [JsonProperty("sent_month")]
        public string SentMonth { get; set; } = DefaultValue.EMPTY_STRING;

        // runway 
        [JsonProperty("runway")]
        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Development);

        [JsonProperty("app_name")]
        public string AppName { get; set; } = AppNames.NameToString(AppNames.Name.GiveAnywhere);

        [JsonProperty("email_template_id")]
        public string EmailTemplateID { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
