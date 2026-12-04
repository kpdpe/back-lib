using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.ScheduleTask.Model
{
    public class ScheduleTaskRequest: LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; }

        [JsonProperty("task_owner_id")]
        public string TaskOwnerID { get; set; }

        [JsonProperty("task_owner_type")]
        public string TaskOwnerType { get; set; }

        // need to pass task type to support different task types, e.g. email, sms, push notification, etc.
        // deserialize the payload based on the task type in the task handler
        [JsonProperty("task_type")]
        public string TaskType { get; set; }
        
        [JsonProperty("task_group")]
        public string TaskGroup { get; set; }
        
        [JsonProperty("scheduled_date")]
        public DateTime ScheduledDate { get; set; }
        
        [JsonProperty("priority")]
        public int Priority { get; set; } = ScheduleTaskPriority.Normal;
        
        [JsonProperty("workflow_id")]
        public string WorkflowID { get; set; }

        [JsonProperty("parent_task_id")]
        public string ParentTaskID { get; set; }

        [JsonProperty("depends_on_task_ids")]
        public List<string> DependsOnTaskIDs { get; set; } =
            new List<string>();

        // need task payload to be a generic object so that we can pass any type of payload for different task types
        // use task type to determine how to deserialize the payload in the task handler
        [JsonProperty("payload")]   
        public object Payload { get; set; }
        
        [JsonProperty("max_attempts")]
        public int MaxAttempts { get; set; } = 3;

        [JsonProperty("next_task_type")]
        public string NextTaskType { get; set; }
        
        [JsonProperty("completion_action_type")]
        public string CompletionActionType { get; set; }
    }
}
