using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("ScheduleNotification")]
    public class ScheduleNotificationDb
    {
        public string NotifyAtUtc { get; set; } = "";
        public string ScheduleLocal { get; set; } = "";
        public string ScheduleTimeZone { get; set; } = "";

        public RecipientSummary? RecipientSummary { get; set; }
        public RecipientSummary? ExecutionRecipientSummary { get; set; }
        public string LastSentEmailID { get; set; } = "";
        public long SentCount { get; set; }
        public long FailedCount { get; set; }


        [PrimaryKey]
        public string ScheduleNotificationID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string GroupType { get; set; } = DonorGroupType.TypeToString(DonorGroupType.Type.Managed);

        public string EmailType { get; set; } = DataModel.Model.EmailType.TypeToString(Model.EmailType.Type.Schedule);

        public List<string> DonorContactGroupIDs { get; set; } = new List<string>();

        public List<string> DonorContactGroupNames { get; set; } = new List<string>();

        public string FromEmailAddress { get; set; } = DefaultValue.EMPTY_STRING;

        public string FromEmailAddressID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        // [MESSA]
        public string Body { get; set; } = DefaultValue.EMPTY_STRING;

        public string EmailTemplateID { get; set; } = DefaultValue.EMPTY_STRING;

        public string EmailTemplateName { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public string NotifyDate { get; set; } = DefaultValue.EMPTY_STRING;

        public long RecipientCount { get; set; } = 0;

        public NotificationDetail? Detail { get; set; } = null;

        public string EventType { get; set; } = DefaultValue.EMPTY_STRING;

        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;




    }
}
