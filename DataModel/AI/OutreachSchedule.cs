using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class OutreachSchedule
    {
        [JsonProperty("outreach_schedule_id")]
        public string OutreachScheduleID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("journey_instance_id")]
        public string JourneyInstanceID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("conversation_id")]
        public string ConversationID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("asset_id")]
        public string AssetID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("asset_type")]
        public string AssetType
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("title")]
        public string Title
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState
        {
            get;
            set;
        } = StatusStateType.StatusToString(StatusStateType.Type.Scheduled);

        [JsonProperty("donor_groups_json")]
        public string DonorGroupsJson
        {
            get;
            set;
        } = DefaultValue.EMPTY_JSON_ARRAY;

        [JsonProperty("schedule_date")]
        public DateTime ScheduledDate
        {
            get;
            set;
        }

        [JsonProperty("processing_date")]
        public DateTime? ProcessingDate
        {
            get;
            set;
        }

        [JsonProperty("completed_date")]
        public DateTime? CompletedDate
        {
            get;
            set;
        }

        [JsonProperty("retry_after_date")]
        public DateTime? RetryAfterDate
        {
            get;
            set;
        }

        [JsonProperty("attempt_count")]
        public int AttemptCount
        {
            get;
            set;
        }

        [JsonProperty("last_error")]
        public string LastError
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime CreateDate
        {
            get;
            set;
        } = DateTime.UtcNow;

        [JsonProperty("last_update")]
        public DateTime LastUpdate
        {
            get;
            set;
        } = DateTime.UtcNow;

    }
}
