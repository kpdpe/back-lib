using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.TaskSchedule.Model
{
    public class ScheduleTaskService
    {
        public async Task<ScheduleTaskDb> ScheduleAsync(
            ScheduleTaskRequest request,
            ILambdaContext context)
        {
            // validate the request payload
            if (FormatValue.IsNull(request))
            {
                throw ResponseStatusException.ResponseStatusFactory.BadRequest($"Request payload is required to schedule a task.");
            }

            // this is required to determine which account the task belongs to
            if (FormatValue.EmptyValue(request.AccountID))
            {
                throw ResponseStatusException.ResponseStatusFactory.BadRequest($"Account ID is required.");
            }

            // this is required to determine the type of task to schedule and the workflow to use
            if (FormatValue.EmptyValue(request.TaskType))
            {
                throw ResponseStatusException.ResponseStatusFactory.BadRequest($"Task Type is required.");
            }

            var now =
                DateTime.UtcNow;

            var task =
                new ScheduleTaskDb
                {
                    ScheduleTaskID =
                        FormatValue.NewID(),

                    AccountID =
                        request.AccountID,

                    // use conversation ID as the task owner ID if a journey is provided, otherwise use an empty string
                    TaskOwnerID =
                        FormatValue.NotNull(request.Journey) ? request.Journey.ConversationID
                            : "",

                    TaskOwnerType = FormatValue.NotNull(request.Journey) ? ScheduleTaskOwnerTypes.Journey 
                            : ScheduleTaskOwnerTypes.Platform,

                    TaskType =
                        request.TaskType,

                    TaskGroup =
                        request.TaskGroup,

                    StatusState =
                        ScheduleTaskStatus.Scheduled,

                    Priority =
                        request.Priority,

                    WorkflowID =
                        string.IsNullOrWhiteSpace(request.WorkflowID)
                            ? FormatValue.NewID()
                            : request.WorkflowID,

                    ParentTaskID =
                        request.ParentTaskID,

                    DependsOnTaskIDs =
                        request.DependsOnTaskIDs ?? new(),

                    CorrelationID =
                        request.CorrelationID,

                    ScheduledDate = FormatValue.Date(
                        request.ScheduledDate, "yyyy-MM-dd"),

                    AttemptCount =
                        0,

                    MaxAttempts =
                        request.MaxAttempts <= 0
                            ? 3
                            : request.MaxAttempts,

                    PayloadJson =
                        request.Payload == null
                            ? "{}"
                            : JsonConvert.SerializeObject(request.Payload),

                    NextTaskType =
                        request.NextTaskType,

                    CompletionActionType =
                        request.CompletionActionType,

                    CreateDate =
                        now,

                    LastUpdate =
                        now
                };

            await DbCRUD<ScheduleTaskDb>.CreateAsync(
                task,
                context);

            return task;
        }
    }
}
