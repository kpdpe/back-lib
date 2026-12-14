using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ScheduleNotification
    {
        [JsonProperty("notify_at_utc")] public string NotifyAtUtc { get; set; } = "";
        [JsonProperty("schedule_local")] public string ScheduleLocal { get; set; } = "";
        [JsonProperty("schedule_time_zone")] public string ScheduleTimeZone { get; set; } = "";

        // Older clients send only notify_date. A changed date must discard the old precise instant.
        public bool ChangesLegacyDate(string existingDate)
        {
            if (!string.IsNullOrWhiteSpace(ScheduleLocal) || string.IsNullOrWhiteSpace(NotifyDate)) return false;
            var formats = new[] { "yyyy-MM-dd", "yyyy-M-d" };
            return !(DateTime.TryParseExact(NotifyDate, formats, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var next) &&
                DateTime.TryParseExact(existingDate, formats, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var previous) && next.Date == previous.Date);
        }

        [JsonProperty("recipient_summary")]
        public RecipientSummary? RecipientSummary { get; set; }
        [JsonProperty("execution_recipient_summary")]
        public RecipientSummary? ExecutionRecipientSummary { get; set; }
        [JsonProperty("last_sent_email_id")]
        public string LastSentEmailID { get; set; } = "";
        [JsonProperty("sent_count")]
        public long SentCount { get; set; }
        [JsonProperty("failed_count")]
        public long FailedCount { get; set; }


        [JsonProperty("notification_id")]
        public string ScheduleNotificationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_group_ids")]
        public List<string>? DonorContactGroupIDs { get; set; } = null;

        [JsonProperty("contact_group_names")]
        public List<string>? DonorContactGroupNames { get; set; } = null;

        [JsonProperty("group_type")]
        public string GroupType
        {
            get => _groupType;
            set { _groupType = value; GroupTypeSpecified = true; }
        }
        private string _groupType = DonorGroupType.TypeToString(DonorGroupType.Type.Managed);
        [JsonIgnore] public bool GroupTypeSpecified { get; private set; }

        [JsonProperty("email_type")]
        public string EmailType { get; set; } = DataModel.Model.EmailType.TypeToString( Model.EmailType.Type.Schedule);

        [JsonProperty("trigger_type")]
        public string TriggerType { get; set; } = CRMTriggerType.TypeToString(CRMTriggerType.Type.NA);

        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("body")]
        public string Body { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("from_address")]
        public string FromEmailAddress { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("from_address_id")]
        public string FromEmailAddressID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("template_id")]
        public string EmailTemplateID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("template_name")]
        public string EmailTemplateName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

        [JsonProperty("app_name")]
        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notify_date")]
        public string NotifyDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("detail")]
        public NotificationDetail? Detail { get; set; } = null;

        [JsonProperty("recipient_count")]
        public long RecipientCount { get; set; } = 0;

        [JsonProperty("event_type")]
        public string EventType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
