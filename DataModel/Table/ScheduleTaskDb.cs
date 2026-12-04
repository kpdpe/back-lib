using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    [Alias("ScheduleTask")]
    public class ScheduleTaskDb
    {
        //-----------------------------------
        // Identity
        //-----------------------------------
        [PrimaryKey]
        public string ScheduleTaskID { get; set; } = DefaultValue.EMPTY_STRING;

        // account ID is used to scope the task to a specific account, if applicable. It can be null for system-level tasks.
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // Task owner ID is used to scope the task to a specific owner, if applicable. It can be null for system-level tasks.
        public string TaskOwnerID { get; set; } = DefaultValue.EMPTY_STRING;

        //-----------------------------------
        // Classification
        //-----------------------------------

        public string TaskOwnerType { get; set; } = DefaultValue.EMPTY_STRING;

        public string TaskType { get; set; } = DefaultValue.EMPTY_STRING;

        public string TaskGroup { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public int Priority { get; set; } = ScheduleTaskPriority.Normal;

        //-----------------------------------
        // Workflow orchestration
        //-----------------------------------

        public string WorkflowID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ParentTaskID { get; set; } = DefaultValue.EMPTY_STRING;

        public List<string> DependsOnTaskIDs { get; set; } =
            new();

        public string CorrelationID { get; set; } = DefaultValue.EMPTY_STRING;

        //-----------------------------------
        // Scheduling
        //-----------------------------------

        public string ScheduledDate { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime? LastAttemptDate { get; set; }

        public DateTime? CompletedDate { get; set; }

        public DateTime? ProcessingExpireDate { get; set; }

        //-----------------------------------
        // Retry
        //-----------------------------------

        public int AttemptCount { get; set; } = 0;

        public int MaxAttempts { get; set; } = 3;

        //-----------------------------------
        // Payload
        //-----------------------------------

        public string PayloadJson { get; set; } = DefaultValue.EMPTY_STRING;

        //-----------------------------------
        // Error tracking
        //-----------------------------------

        public string LastError { get; set; } = DefaultValue.EMPTY_STRING;

        //-----------------------------------
        // Continuation
        //-----------------------------------

        public string NextTaskType { get; set; } = DefaultValue.EMPTY_STRING;

        public string CompletionActionType { get; set; } = DefaultValue.EMPTY_STRING;

        //-----------------------------------
        // Audit
        //-----------------------------------

        public DateTime CreateDate { get; set; }

        public DateTime LastUpdate { get; set; }

        //-----------------------------------
        // Execution locking / idempotency
        //-----------------------------------
        public string LeaseOwnerID { get; set; } = DefaultValue.EMPTY_STRING;

        public string IdempotencyKey { get; set; } = DefaultValue.EMPTY_STRING;

        public string ExternalReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        //-----------------------------------
        // Resource context
        //-----------------------------------
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ResourceType { get; set; } = DefaultValue.EMPTY_STRING;

        public string ResourceID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ResourceName { get; set; } = DefaultValue.EMPTY_STRING;

        //-----------------------------------
        // Scheduling metadata
        //-----------------------------------
        public DateTime? NotBeforeDate { get; set; }

        public DateTime? FailedDate { get; set; }

        public DateTime? CancelledDate { get; set; }

        //-----------------------------------
        // Result tracking
        //-----------------------------------
        public string ResultJson { get; set; } = DefaultValue.EMPTY_STRING;
    }
}