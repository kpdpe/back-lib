using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Amazon.SimpleEmailV2.Model;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Queue.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using static ScanPay.DataModel.Model.PlatformContentTemplate;

namespace ScanPay.Notification.Model
{
    public class NotificationOperation : BaseLambdaClass
    {
        public static void AssertProcessedEmailResponse(string payload)
        {
            var envelope = Newtonsoft.Json.Linq.JObject.Parse(payload);
            var statusCode = envelope.GetValue("statusCode", StringComparison.OrdinalIgnoreCase);
            if (statusCode != null)
            {
                if ((int)statusCode < 200 || (int)statusCode >= 300)
                    throw ResponseStatusException.ResponseStatusFactory.Failed("Email sender rejected the request. Review delivery before retrying.");
                var body = envelope.GetValue("body", StringComparison.OrdinalIgnoreCase);
                envelope = body?.Type == Newtonsoft.Json.Linq.JTokenType.String
                    ? Newtonsoft.Json.Linq.JObject.Parse((string)body) : body as Newtonsoft.Json.Linq.JObject;
            }
            var result = envelope?.ToObject<LambdaResponse>();
            if (result == null || envelope.GetValue("status", StringComparison.OrdinalIgnoreCase) == null || !result.Success || result.Code < 200 || result.Code >= 300)
                throw ResponseStatusException.ResponseStatusFactory.Failed("Email sender did not confirm success. Review delivery before retrying.");
        }

        public static async Task SendEmailAsync(EmailMessageRequest emailRequest, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(emailRequest))
                {
                    await Publisher.PublishEmailMessageAsync(emailRequest, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("NotificationOperation::SendEmailAsync", ex, context);
                throw;
            }

        }

        public static async Task SendEmailAsync(string email, string subject, string message, List<MessageTag> tags, bool asHtml, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(email))
                {
                    EmailMessageRequest emailMessageRequest = new EmailMessageRequest()
                    {
                        From = FromEmail.NameToString(FromEmail.Name.NoReply),
                        To = new List<string>() { email },
                        Subject = subject,
                        Message = message,
                        Tags = tags,
                        AsHtml = asHtml
                    };

                    await Publisher.PublishEmailMessageAsync(emailMessageRequest, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("NotificationOperation::SendEmailAsync", ex, context);
                throw;
            }
        }

        public static async Task SendEmailAsync(string fromEmail, string toEmail, string subject, string message, List<MessageTag> tags, bool asHtml, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(toEmail))
                {
                    EmailMessageRequest emailMessageRequest = new EmailMessageRequest()
                    {
                        From = fromEmail,
                        To = new List<string>() { toEmail },
                        Subject = subject,
                        Message = message,
                        Tags = tags,
                        AsHtml = asHtml
                    };

                    await Publisher.PublishEmailMessageAsync(emailMessageRequest, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("NotificationOperation::SendEmailAsync", ex, context);
                throw;
            }
        }

        public static async Task ProcessEmailAsync(string fromEmail, string toEmail, string subject, string message, List<MessageTag> tags, bool asHtml, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(toEmail))
                {
                    EmailMessageRequest emailMessageRequest = new EmailMessageRequest()
                    {
                        From = fromEmail,
                        To = new List<string>() { toEmail },
                        Subject = subject,
                        Message = message,
                        Tags = tags,
                        AsHtml = asHtml
                    };

                    InvokeResponse response = await InvokeAsync("scanpay_process_email", JsonConvert.SerializeObject(emailMessageRequest), context);
                    AssertProcessedEmailResponse(System.Text.Encoding.UTF8.GetString(response.Payload.ToArray()));
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("NotificationOperation::ProcessEmailAsync", ex, context);
                throw;
            }
        }

        public static async Task SendEmailAsync(string email, string subject, string message, List<string> cc, List<string> bcc, List<MessageTag> tags, bool asHtml, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(email))
                {
                    EmailMessageRequest emailMessageRequest = new EmailMessageRequest()
                    {
                        From = FromEmail.NameToString(FromEmail.Name.NoReply),
                        To = new List<string>() { email },
                        Subject = subject,
                        Message = message,
                        CC = cc,
                        BCC = bcc,
                        Tags = tags,
                        AsHtml = asHtml
                    };

                    await Publisher.PublishEmailMessageAsync(emailMessageRequest, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("NotificationOperation::SendEmailAsync", ex, context);
                throw;
            }
        }

        public static async Task SendEmailAsync(string email, string subject, string message, List<string> cc, List<string> bcc, string from, List<MessageTag> tags, bool asHtml, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(email))
                {
                    EmailMessageRequest emailMessageRequest = new EmailMessageRequest()
                    {
                        From = from,
                        To = new List<string>() { email },
                        Subject = subject,
                        Message = message,
                        CC = cc,
                        BCC = bcc,
                        Tags =tags,
                        AsHtml = asHtml
                    };

                    await Publisher.PublishEmailMessageAsync(emailMessageRequest, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("NotificationOperation::SendEmailAsync", ex, context);
                throw;
            }
        }

        public static async Task SendEmailAsync(string fromAddress, string email, MessageContent content, List<MessageTag> tags, bool asHtml, ILambdaContext context)
        {
            try
            {
                await Publisher.PublishEmailMessageAsync(fromAddress, email, content, tags, asHtml, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("NotificationOperation::SendEmailAsync", ex, context);
                throw;
            }
        }

        public static async Task<string> GetEmailContentAsync(string emailName, ILambdaContext context)
        {
            string emailContent = "";

            try
            {
                string runway = AWSBaseClass.GetAlias(context);
                if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
                {
                    runway = "prod";
                }
                else
                {
                    runway = "dev";
                }

                string templateWithoutExtension = Path.GetFileNameWithoutExtension(emailName);
                string dbKey = $"{templateWithoutExtension}-{runway}";

                emailContent = MemcachedStore.Get<string>(
                    MemcachedStore.GetCacheKey(MemcachedStore.EMAIL_CONTENT_FORMAT_KEY, dbKey), context);

                if (FormatValue.IsNull(emailContent))
                {
                    // get from dbase first - if nothing is there, then look for it in S3
                    NotificationEmailDb dbNotificationEmail = await DbCRUD<NotificationEmailDb>.ReadAsync(dbKey, context);
                    if (FormatValue.NotNull(dbNotificationEmail))
                    {
                        emailContent = dbNotificationEmail.EmailContent;

                        if (FormatValue.NotEmptyValue(emailContent))
                        {
                            MemcachedStore.AddOrUpdate<string>(
                                MemcachedStore.GetCacheKey(MemcachedStore.EMAIL_CONTENT_FORMAT_KEY, dbKey), emailContent, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("NotificationOperation::ReadEmailContentFromDbAsync", ex, context);
                throw;
            }

            return emailContent;    
        }

        public static async Task<string> GetEmailTemplateContentAsync(string template, Dictionary<string, object> htblTokens, ILambdaContext context)
        {
            string emailTemplateContent = "";

            string content = await GetEmailTemplateContentAsync(template, context);
            if (FormatValue.NotEmptyValue(content))
            {
                emailTemplateContent = FormatValue.ReplaceContentToken(content, htblTokens);
            }

            return emailTemplateContent;
        }


        public static async Task<string> GetEmailTemplateContentAsync(string template, ILambdaContext context)
        {
            string emailTemplateContent = "";

            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                runway = "prod";
            }
            else 
            {
                runway = "dev";
            }

            string templateWithoutExtension = Path.GetFileNameWithoutExtension(template);
            string dbKey = $"{templateWithoutExtension}-{runway}";
            
            emailTemplateContent = MemcachedStore.Get<string>(
                MemcachedStore.GetCacheKey(MemcachedStore.EMAIL_TEMPLATE_FORMAT_KEY, dbKey), context);

            if (FormatValue.EmptyValue(emailTemplateContent))
            {
                // try dnamodb first
                NotificationEmailDb dbNotificationEmail = await DbCRUD<NotificationEmailDb>.ReadAsync(dbKey, context);
                if (FormatValue.NotNull(dbNotificationEmail))
                {
                    emailTemplateContent = dbNotificationEmail.EmailContent;
                }
                else
                {
                    // try S3
                    AccountCredentials devopsCredentials = AppConfigSettings.GetDevOpsSettings(context);
                    if (FormatValue.NotNull(devopsCredentials))
                    {
                        S3CloudStorage storage = new S3CloudStorage(devopsCredentials.Key, await DataOperation.DecryptDataAsync(devopsCredentials.Secret, "", context), context);
                        if (FormatValue.NotNull(storage))
                        {
                            emailTemplateContent = await storage.GetTemplateContentAsync(template);
                        }
                    }
                }

                if (FormatValue.NotEmptyValue(emailTemplateContent))
                {
                    MemcachedStore.AddOrUpdate<string>(
                        MemcachedStore.GetCacheKey(MemcachedStore.EMAIL_TEMPLATE_FORMAT_KEY, dbKey), emailTemplateContent, context);
                }
            }

            return emailTemplateContent;
        }

        public static async Task<string> GetMessageContentFromDbAsync(string template, Dictionary<string, object> htblTokens, ILambdaContext context, bool isReceipt=false)
        {
            string emailMessageContent = "";

            string templateMessageContent = "";

            if (isReceipt)
            {
                templateMessageContent = await GetEmailTemplateContentAsync(MessageTemplate.NameToString(MessageTemplate.Name.ReceiptTemplate), htblTokens, context);
            }
            else
            {
                templateMessageContent = await GetEmailTemplateContentAsync(MessageTemplate.NameToString(MessageTemplate.Name.NotificationEmailTemplate), htblTokens,context);
            }

            if (FormatValue.NotEmptyValue(templateMessageContent))
            {
                // replace subject, organization, organization_url
                templateMessageContent = FormatValue.ReplaceContentToken(templateMessageContent, htblTokens);

                // get email content
                string emailContent = await NotificationOperation.GetEmailContentAsync(template, context);

                if (FormatValue.NotEmptyValue(emailContent))
                {

                    // replace email content with tokens
                    string messageContent = FormatValue.ReplaceContentToken(emailContent, htblTokens);

                    // replace [MESSAGE]
                    Dictionary<string, object>  htblMessage = new Dictionary<string, object>()
                    {
                        {ContentToken.TypeToToken(ContentToken.Type.Message), messageContent }
                    };

                    emailMessageContent = FormatValue.ReplaceContentToken(templateMessageContent, htblMessage);
                }
            }

            return emailMessageContent;
        }

        public static async Task TriggerCRMEventAsync(string organizationID, string triggerType, string eventType, string eventTypeID, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(organizationID))
            {
                CRMTriggerEventPayload payloadData = new CRMTriggerEventPayload()
                {
                    AccountID = organizationID,
                    TriggerType = triggerType,
                    EventType = eventType,
                    EventTypeID = eventTypeID
                };

                QueuePayload payload = new QueuePayload()
                {
                    QueueName = QueueName.NameToString(QueueName.Name.ProcessCRM),
                    AppName = AWSBaseClass.GetAliasApp(context),
                    Runway = AWSBaseClass.GetAlias(context),
                    Data = JsonConvert.SerializeObject(payloadData),
                    Type = PayloadType.TypeToString(PayloadType.Type.ProcessTriggerEvent)
                };

                await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessCRM, payload, context);
            }
        }

        public static async Task SendEmailAsync(string fromAddress, string email, MessageContent content, List<MessageTag> tags, bool asHtml, Attachment attachment, ILambdaContext context)
        {
            try
            {
                //!TODO
                await Publisher.PublishEmailMessageAsync(fromAddress, email, content, tags, asHtml, attachment, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("NotificationOperation::SendEmailAsync", ex, context);
                throw;
            }
        }
    }
}
