using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    // Send email task will create an entry to the ScheduleNotification table.  The schedule notification will be tracked
    // by the notification_email_type_id so that all scheduled eamsils will be centralized in the ScheduleNotification table. 
    // Schedule email tasks will have an entry in the ScheduleTask table with task_type = "send_email" and payload = SendEmailTask.
    // The ScheduleNotification table will have an entry for each scheduled email with notification_email_type_id = schedule_task_id.
    // The ScheduleNotification table will be used to track the status of the scheduled email and to send the email when the scheduled time arrives.

    public class SendEmailTask
    {
        // which account
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // from address
        [JsonProperty("from_email_address")]
        public string FromEmailAddress { get; set; } = DefaultValue.EMPTY_STRING;

        // subject of the email
        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        // subject of the email
        [JsonProperty("content")]
        public string Content { get; set; } = DefaultValue.EMPTY_STRING;

        // need ID as we will need to grab a signature for the from address
        [JsonProperty("from_email_address_id")]
        public string FromEmailAddressID { get; set; } = DefaultValue.EMPTY_STRING;

        // id of the email template in CRMEmailTemplate
        [JsonProperty("email_template_id")]
        public string TemplateID { get; set; } = DefaultValue.EMPTY_STRING;

        // id of the email template in CRMEmailTemplate
        [JsonProperty("email_template_name")]
        public string TemplateName { get; set; } = DefaultValue.EMPTY_STRING;

        // contact group id -- could be null if it's from tragger condition. if group_id == organization_id => all contacts in the organization.   
        [JsonProperty("group_ids")]
        public List<string> GroupIDs { get; set; } = new List<string>();

        // contact group names
        [JsonProperty("group_names")]
        public List<string> GroupNames { get; set; } = new List<string>();

        // contact group type: all, mananged, or    
        [JsonProperty("group_type")]
        public string GroupType { get; set; } = DonorGroupType.TypeToString(DonorGroupType.Type.Managed);

        // type: adhoc, scheduled, or triggered
        [JsonProperty("notification_email_type")]
        public string NotificationEmailType { get; set; } = EmailType.TypeToString(EmailType.Type.Schedule);

        // type: campaign, event, store,...,etc
        [JsonProperty("channel_type")]
        public string ChannelType { get; set; } = DataModel.Model.EventType.TypeToString(DataModel.Model.EventType.Type.Campaign);

        // channel type id: campaign_id, event_id, store_id,...,etc
        [JsonProperty("channel_type_id")]
        public string ChannelTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // schedule date: the date when the email will be sent.  This is used to create a schedule notification entry in the ScheduleNotification table.
        [JsonProperty("schedule_date")]
        public string ScheduleDate { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
