using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("OutreachSchedule")]
    public class OutreachScheduleDb
    {
        [PrimaryKey]
        public string OutreachScheduleID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string AccountID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string JourneyInstanceID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string ConversationID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string AssetID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string AssetType
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string Title 
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string Description
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string StatusState
        {
            get;
            set;
        } = StatusStateType.StatusToString(StatusStateType.Type.Scheduled);

        public string DonorGroupsJson
        {
            get;
            set;
        } = DefaultValue.EMPTY_JSON_ARRAY;

        public DateTime ScheduledDate
        {
            get;
            set;
        }

        public DateTime? ProcessingDate
        {
            get;
            set;
        }

        public DateTime? CompletedDate
        {
            get;
            set;
        }

        public DateTime? RetryAfterDate
        {
            get;
            set;
        }

        public int AttemptCount
        {
            get;
            set;
        }

        public string LastError
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate
        {
            get;
            set;
        } = DateTime.UtcNow;

        public DateTime LastUpdate
        {
            get;
            set;
        } = DateTime.UtcNow;
    }
}
