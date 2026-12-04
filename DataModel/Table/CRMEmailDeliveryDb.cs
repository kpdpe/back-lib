using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    [Alias("CRMEmailDelivery")]
    public class CRMEmailDeliveryDb
    {
        [PrimaryKey]
        public string EmailDeliveryID { get; set; } = DefaultValue.EMPTY_STRING;

        // id back to to CRMSentEmail
        public string SentEmailID { get; set; } = DefaultValue.EMPTY_STRING;

        // id back to SES
        public string SESMessageID { get; set; } = DefaultValue.EMPTY_STRING;

        // from email
        public string FromEmail { get; set; } = DefaultValue.EMPTY_STRING;

        // from email id 
        public string FromEmailID { get; set; } = DefaultValue.EMPTY_STRING;

        // date of delivery - yyyy-mm-dd
        public string DeliveryDate { get; set; } = DefaultValue.EMPTY_STRING;

        // month of delivery - yyyy-mm... support monthly count for subscription support
        public string DeliveryMonth { get; set; } = DefaultValue.EMPTY_STRING;

        // deliver, bounce, .., etc
        public string DeliveryStatus { get; set; } = EmailDeliveryStatus.StatusToString(EmailDeliveryStatus.Status.NA);

        // delivery datetime
        public DateTime DeliveryDateTime { get; set; } = DateTime.UtcNow;

        // read status - read/unread 
        public string ReadStatus { get; set; } = EmailReadStatus.StatusToString(EmailReadStatus.Status.Unread);

        // open datetime
        public DateTime? OpenDateTime { get; set; } = null;

        // Set by trusted privacy policy, never by a template author.
        public bool OpenTrackingRestricted { get; set; }

        // organization
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // adhoc, schedule, trigger, or segmentation  
        public string SourceType { get; set; } = DefaultValue.EMPTY_STRING;

        // id for the source type -- this will contain templateid, groupid, trigger condition, etc.  
        public string SourceTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // id of the contact 
        public string ContactID { get; set; } = DefaultValue.EMPTY_STRING;

        // contact email 
        public string ContactEmail { get; set; } = DefaultValue.EMPTY_STRING;

        // runway 
        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Development);

        // group id  
        public string ContactGroupID { get; set; } = DefaultValue.EMPTY_STRING;

        // group name  
        public string ContactGroupName { get; set; } = DefaultValue.EMPTY_STRING;

        // template id  
        public string EmailTemplateID { get; set; } = DefaultValue.EMPTY_STRING;

        // template name  
        public string EmailTemplateName { get; set; } = DefaultValue.EMPTY_STRING;

        // action tracking 
        public Dictionary<string, ActionTracking> ActionsTracking { get; set; } = new Dictionary<string, ActionTracking>();

        // Revision shared by all tracking writers; absent on legacy records means zero.
        public long TrackingVersion { get; set; }
        public DateTime? DeliveryStatusDateTime { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public DateTime? ClickedAt { get; set; }
        public DateTime? BouncedAt { get; set; }
        public DateTime? ComplainedAt { get; set; }
        public DateTime? RejectedAt { get; set; }
        public DateTime? SentAt { get; set; }
        public string MarketingCampaignID { get; set; } = "";
        public string MarketingEmailType { get; set; } = "";
        public bool IsTest { get; set; }
        public List<string> ProcessedTrackingTransactions { get; set; } = new List<string>();

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        // is there a action section - does this email have any tracking actions
        public bool HasActionSection { get; set; } = false;

        // if there are tracking actions - does it contain at least one trackable action
        public bool HasTrackableAction { get; set; } = false;

    }
}
