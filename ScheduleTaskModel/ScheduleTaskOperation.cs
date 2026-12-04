using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.CRM.Model;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Threading.Tasks;

namespace ScanPay.ScheduleTask.Model
{
    public class ScheduleTaskOperation : BaseLambdaClass
    {
        public static async Task<ScheduleTaskDb> CreateTaskAsync(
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

            string taskID = "";

            if (FormatValue.IsEqual(request.TaskType, ScheduleTaskTypes.SendEmail))
            {
                // create schedule notification task for email - will use the task ID as the notification ID
                // so that the notification can be tracked and updated as the task is processed
                // same taskID can be used for the notification ID to link the task and notification together

                SendEmailTask emailTask = JsonConvert.DeserializeObject<SendEmailTask>(request.Payload?.ToString());
                if(FormatValue.IsNull(emailTask))
                {
                    throw ResponseStatusException.ResponseStatusFactory.BadRequest($"Payload is required for task type '{request.TaskType}'.");
                }

                ScheduleNotification notification = new ScheduleNotification()
                {
                    DonorContactGroupIDs = emailTask.GroupIDs,
                    DonorContactGroupNames = emailTask.GroupNames,
                    EmailTemplateID = emailTask.TemplateID,
                    EmailTemplateName = emailTask.TemplateName,
                    FromEmailAddress = emailTask.FromEmailAddress,
                    EmailType = emailTask.NotificationEmailType,
                    GroupType = emailTask.GroupType,
                    Subject = emailTask.Subject,
                    OrganizationID = request.AccountID,
                    StatusState = StatusStateType.StatusToString(StatusStateType.Type.Scheduled),
                    EventID = emailTask.ChannelTypeID,
                    EventType = emailTask.ChannelType,
                    FromEmailAddressID = emailTask.FromEmailAddressID,
                    NotifyDate = emailTask.ScheduleDate,
                    CreateDate = DateTime.UtcNow
                };

                taskID = await CRMOperation.CreateScheduleNotificationAsync(request.AccountID, notification, context);
            }
            else if (FormatValue.IsEqual(request.TaskType, ScheduleTaskTypes.CreateSocialPost))
            {
                // place holder for future implementation of social post scheduling
                throw ResponseStatusException.ResponseStatusFactory.BadRequest($"Task Type '{request.TaskType}' is not supported.");
            }
            else 
            {
                throw ResponseStatusException.ResponseStatusFactory.BadRequest($"Task Type '{request.TaskType}' is not supported.");
            }

            var now =
                DateTime.UtcNow;

            var task =
                new ScheduleTaskDb
                {
                    ScheduleTaskID =
                        taskID,

                    AccountID =
                        request.AccountID,

                    // use conversation ID as the task owner ID if a journey is provided, otherwise use an empty string
                    TaskOwnerID = 
                        request.TaskOwnerID,

                    TaskOwnerType = 
                        request.TaskOwnerType,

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
    