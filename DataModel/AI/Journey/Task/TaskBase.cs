using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public abstract class TaskBase
    {
        [JsonProperty("task_id")]
        public string TaskID { get; set; } =
            Guid.NewGuid().ToString();

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; }

        [JsonProperty("account_id")]
        public string AccountID { get; set; }

        [JsonProperty("workflow_id")]
        public string WorkflowID { get; set; }

#if false
        [JsonProperty("task_type")]
        public string TaskType { get; set; } 
#endif

        [JsonProperty("status_state")]
        public string StatusState { get; set; } =
            TaskStatus.Scheduled;

        [JsonProperty("priority")]
        public int Priority { get; set; }

        [JsonProperty("scheduled_date")]
        public DateTime ScheduledDate { get; set; }

        [JsonProperty("lease_expiration_date")]
        public DateTime? LeaseExpirationDate { get; set; }

        [JsonProperty("attempt_count")]
        public int AttemptCount { get; set; }

        [JsonProperty("last_attempt_date")]
        public DateTime? LastAttemptDate { get; set; }

        [JsonProperty("completed_date")]
        public DateTime? CompletedDate { get; set; }

        [JsonProperty("error_message")]
        public string ErrorMessage { get; set; }

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } =
            DateTime.UtcNow;

        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } =
            DateTime.UtcNow;

        public abstract string GetTaskType();
    }
}
