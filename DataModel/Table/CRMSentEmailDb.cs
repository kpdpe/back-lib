using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("CRMSentEmail")]
    public class CRMSentEmailDb
    {
        public RecipientSummary? RecipientSummary { get; set; }
        public long FailedCount { get; set; }

        //!TODO: add SentEmailID to CRMEmailDelivery
        [PrimaryKey]
        public string SentEmailID { get; set; } = DefaultValue.EMPTY_STRING;

        // timestamp when email is sent
        public DateTime SentTimeStamp { get; set; } = DefaultValue.UtcNow();

        // id of the organization
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // adhoc, schedule and trigger
        public string EmailType { get; set; } = DataModel.Model.EmailType.TypeToString(Model.EmailType.Type.NA);

        // adhoc = "", schedule/trigger=schedule_id
        public string EmailTypeID { get; set; } = DataModel.Model.EmailType.TypeToString(Model.EmailType.Type.NA);

        // na=individual, managed=created by nonprofit, segmented=platform defined, all=all contacts in the organization
        public string GroupType { get; set; } = DonorGroupType.TypeToString(DonorGroupType.Type.NA);

        // can only group by group type to avoid delivering multiple emails to the same contact.  NO mixing group types in group ids
        public List<string> GroupIDs { get; set; } = new List<string>();

        // names for the group ids
        public List<string> GroupNames { get; set; } = new List<string>();

        // individual donor contact id
        public string ContactID { get; set; } = DefaultValue.EMPTY_STRING;

        // from email address id
        public string FromEmailAddressID { get; set; } = DefaultValue.EMPTY_STRING;

        // from email address
        public string FromEmailAddress { get; set; } = DefaultValue.EMPTY_STRING;

        // subject
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        // number of emails sent - has to be at least 1
        public long SentEmails { get; set; } = 1;

        // emails delivered from send
        public long DeliveredEmails { get; set; } = 0;

        // emails bounced from send
        public long BouncedEmails { get; set; } = 0;

        // emails bounced from send
        public long OpenedEmails { get; set; } = 0;

        // month of delivery - yyyy-mm... support monthly count for subscription support
        public string SentMonth { get; set; } = DefaultValue.EMPTY_STRING;

        // runway 
        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Development);

        // name of the app
        public string AppName { get; set; } = AppNames.NameToString(AppNames.Name.GiveAnywhere);

        // id of the email template
        public string EmailTemplateID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
