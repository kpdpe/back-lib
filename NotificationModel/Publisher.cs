using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Amazon.SimpleEmailV2.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Queue.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using static ScanPay.DataModel.Model.PlatformContentTemplate;

namespace ScanPay.Notification.Model
{
    public class Publisher
    {
        public class GetUserProfileRequest
        {
            [JsonProperty("account_id")]
            public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;
        }

        public class UserProfile
        {
            [JsonProperty("account_id")]
            public string ID { get; set; } = DefaultValue.EMPTY_STRING;

            [JsonProperty("user_name")]
            public string Username { get; set; } = DefaultValue.EMPTY_STRING;

            [JsonProperty("first_name")]
            public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

            [JsonProperty("middle_name")]
            public string MiddleName { get; set; } = DefaultValue.EMPTY_STRING;

            [JsonProperty("last_name")]
            public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

            [JsonProperty("email")]
            public string Email { get; set; } = DefaultValue.EMPTY_STRING;

            [JsonProperty("phone_number")]
            public string Phone { get; set; } = DefaultValue.EMPTY_STRING;
        }

        protected static async Task<UserProfile> GetProfileAsync(string accountID, ILambdaContext context)
        {
            UserProfile profile = new UserProfile();

            try
            {
                GetUserProfileRequest getProfile = new GetUserProfileRequest()
                {
                    AccountID = accountID
                };

                InvokeResponse response = await BaseLambdaClient.InvokeAsync("scanpay_get_profile", JsonConvert.SerializeObject(getProfile), context);
                string profileJson = BaseLambdaClient.MemoryStreamToString(response.Payload);

                if (FormatValue.NotEmptyValue(profileJson))
                {
                    profile = JsonConvert.DeserializeObject<UserProfile>(profileJson);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Publisher::GetProfileAsync", ex, context);
                throw;
            }

            return profile;
        }

        public static async Task PublishMessageAsync(string accountID, string subject, string templateName, Dictionary<string, object> tokenKeyValues, List<MessageTag> tags, ILambdaContext context)
        {
            try
            {
                SendMessageRequest request = new SendMessageRequest()
                {
                    AccountID = accountID,
                    Subject = subject,
                    TemplateName = templateName,
                    TokenKeyValues = tokenKeyValues,
                    Tags = tags
                };

                await BaseLambdaClient.InvokeAsync("scanpay_send_message", JsonConvert.SerializeObject(request), context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Publisher::SendMessage", ex, context);
                throw;
            }
        }

        public static async Task PublishMessageAsync(string accountID, MessageContent content, List<MessageTag> tags, ILambdaContext context)
        {
            try
            {
                SendMessageRequest request = new SendMessageRequest()
                {
                    AccountID = accountID,
                    Message = content.Message,
                    Subject = content.Subject,
                    TemplateName = content.TemplateName,
                    TokenKeyValues = content.TokenKeyValues,
                    Tags = tags
                };

                await BaseLambdaClient.InvokeAsync("scanpay_send_message", JsonConvert.SerializeObject(request), context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Publisher::SendMessage", ex, context);
                throw;
            }
        }

        public static async Task PublishTextMessageAsync(string accountID, MessageContent content,ILambdaContext context)
        {
            try
            {
                UserProfile profile = await GetProfileAsync(accountID, context);
                TextMessageRequest textMessage = new TextMessageRequest()
                {
                    Message = content.Message,
                    Subject = content.Subject,
                    PhoneNumber = profile.Phone
                };

                await BaseLambdaClient.InvokeAsync("scanpay_text_message", JsonConvert.SerializeObject(textMessage), context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Publisher::PublishTextMessageAsync", ex, context);
                throw;
            }
        }

        public static async Task PublishEmailMessageAsync(string accountID, MessageContent content, List<MessageTag> tags, bool asHtml, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(content))
                {
                    UserProfile profile = await GetProfileAsync(accountID, context);
                    if (FormatValue.NotNull(profile))
                    {
                        if (FormatValue.NotNull(content))
                        {
                            // put in in the queue for processing.
                            EmailMessageRequest data = new EmailMessageRequest()
                            {
                                From = "temp-replace@scanpay.io",
                                Message = content.Message,
                                Subject = content.Subject,
                                TemplateName = content.TemplateName,
                                TokenKeyValues = content.TokenKeyValues,
                                To = new List<string>() { profile.Email },
                                Tags = tags,
                                AsHtml = asHtml
                            };

                            QueuePayload payload = new QueuePayload()
                            {
                                QueueName = QueueName.NameToString(QueueName.Name.ProcessNotification),
                                AppName = AWSBaseClass.GetAliasApp(context),
                                Runway = AWSBaseClass.GetAlias(context),
                                Data = JsonConvert.SerializeObject(data),
                                Type = PayloadType.TypeToString(PayloadType.Type.EmailMessage)
                            };

                            await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessNotification, payload, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Publisher::PublishEmailMessageAsync", ex, context);
                throw;
            }
        }

        public static async Task PublishEmailMessageAsync(string fromAddress, string toAddress, string subject, string message, List<MessageTag> tags, bool asHtml, ILambdaContext context)
        {
            try
            {
                MessageContent content = new MessageContent()
                {
                    Subject = subject,
                    Message = message
                };

                List<string> toAddresses = new List<string>() { toAddress };
                await PublishEmailMessageAsync(fromAddress, toAddresses, content, tags, asHtml, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Publisher::PublishEmailMessageAsync", ex, context);
                throw;
            }
        }

        public static async Task PublishEmailMessageAsync(string fromAddress, string toAddress, MessageContent content, List<MessageTag> tags, bool asHtml, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(content))
                {
                    // put in in the queue for processing.
                    EmailMessageRequest data = new EmailMessageRequest()
                    {
                        From = fromAddress,
                        Message = content.Message,
                        Subject = content.Subject,
                        TemplateName = content.TemplateName,
                        TokenKeyValues = content.TokenKeyValues,
                        To = new List<string>() { toAddress },
                        Tags = tags,
                        AsHtml = asHtml
                    };

                    QueuePayload payload = new QueuePayload()
                    {
                        QueueName = QueueName.NameToString(QueueName.Name.ProcessNotification),
                        AppName = AWSBaseClass.GetAliasApp(context),
                        Runway = AWSBaseClass.GetAlias(context),
                        Data = JsonConvert.SerializeObject(data),
                        Type = PayloadType.TypeToString(PayloadType.Type.EmailMessage)
                    };

                    await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessNotification, payload, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Publisher::PublishEmailMessageAsync", ex, context);
                throw;
            }
        }

        public static async Task PublishEmailMessageAsync(string fromAddress, string toAddress, MessageContent content, List<MessageTag> tags, bool asHtml, Attachment attachment, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(content))
                {
                    // put in in the queue for processing.
                    EmailMessageRequest data = new EmailMessageRequest()
                    {
                        From = fromAddress,
                        Message = content.Message,
                        Subject = content.Subject,
                        TemplateName = content.TemplateName,
                        TokenKeyValues = content.TokenKeyValues,
                        To = new List<string>() { toAddress },
                        Tags = tags,
                        AsHtml = asHtml,
                        Attachment = attachment
                    };

                    QueuePayload payload = new QueuePayload()
                    {
                        QueueName = QueueName.NameToString(QueueName.Name.ProcessNotification),
                        AppName = AWSBaseClass.GetAliasApp(context),
                        Runway = AWSBaseClass.GetAlias(context),
                        Data = JsonConvert.SerializeObject(data),
                        Type = PayloadType.TypeToString(PayloadType.Type.EmailMessage)
                    };

                    await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessNotification, payload, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Publisher::PublishEmailMessageAsync", ex, context);
                throw;
            }
        }


        public static async Task PublishEmailMessageAsync(string fromAddress, List<string> toAddresses, MessageContent content, List<MessageTag> tags, bool asHtml, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(content))
                {
                    // put in in the queue for processing.

                    EmailMessageRequest data = new EmailMessageRequest()
                    {
                        From = fromAddress,
                        Message = content.Message,
                        Subject = content.Subject,
                        TemplateName = content.TemplateName,
                        To = toAddresses,
                        Tags = tags,
                        AsHtml = asHtml
                    };

                    QueuePayload payload = new QueuePayload()
                    {
                        QueueName = QueueName.NameToString(QueueName.Name.ProcessNotification),
                        AppName = AWSBaseClass.GetAliasApp(context),
                        Runway = AWSBaseClass.GetAlias(context),
                        Data = JsonConvert.SerializeObject(data),
                        Type = PayloadType.TypeToString(PayloadType.Type.EmailMessage)
                    };

                    await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessNotification, payload, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Publisher::PublishEmailMessageAsync", ex, context);
                throw;
            }
        }

        public static async Task PublishEmailMessageAsync(EmailMessageRequest emailMessageRequest, ILambdaContext context)
        {
            try
            {
                // put in in the queue for processing.
                if (FormatValue.NotNull(emailMessageRequest))
                {
                    QueuePayload payload = new QueuePayload()
                    {
                        QueueName = QueueName.NameToString(QueueName.Name.ProcessNotification),
                        AppName = AWSBaseClass.GetAliasApp(context),
                        Runway = AWSBaseClass.GetAlias(context),
                        Data = JsonConvert.SerializeObject(emailMessageRequest),
                        Type = PayloadType.TypeToString(PayloadType.Type.EmailMessage)
                    };

                    await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessNotification, payload, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Publisher::PublishEmailMessageAsync", ex, context);
                throw;
            }
        }


        public static async Task PublishEmailTemplateMessageAsync(string fromAddress, List<string> toAddresses, string subject, string template, Dictionary<string, object> htblToken, List<MessageTag> tags, bool asHtml, ILambdaContext context)
        {
            try
            {
                // put in in the queue for processing.
                EmailMessageRequest data = new EmailMessageRequest()
                {
                    From = fromAddress,
                    TokenKeyValues = htblToken,
                    Subject = subject,
                    TemplateName = template,
                    To = toAddresses,
                    Tags = tags,
                    AsHtml = asHtml
                };

                QueuePayload payload = new QueuePayload()
                {
                    QueueName = QueueName.NameToString(QueueName.Name.ProcessNotification),
                    AppName = AWSBaseClass.GetAliasApp(context),
                    Runway = AWSBaseClass.GetAlias(context),
                    Data = JsonConvert.SerializeObject(data),
                    Type = PayloadType.TypeToString(PayloadType.Type.EmailMessage)
                };

                await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessNotification, payload, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Publisher::PublishEmailMessageAsync", ex, context);
                throw;
            }
        }

        public static async Task PublishEmailTemplateIDMessageAsync(string fromAddress, List<string> toAddresses, string subject, string templateID, Dictionary<string, object> htblToken, List<MessageTag> tags, bool asHtml, ILambdaContext context)
        {
            try
            {
                // put in in the queue for processing.
                EmailMessageRequest data = new EmailMessageRequest()
                {
                    From = fromAddress,
                    TokenKeyValues = htblToken,
                    Subject = subject,
                    TemplateID = templateID,
                    To = toAddresses,
                    Tags = tags,
                    AsHtml = asHtml
                };

                QueuePayload payload = new QueuePayload()
                {
                    QueueName = QueueName.NameToString(QueueName.Name.ProcessNotification),
                    AppName = AWSBaseClass.GetAliasApp(context),
                    Runway = AWSBaseClass.GetAlias(context),
                    Data = JsonConvert.SerializeObject(data),
                    Type = PayloadType.TypeToString(PayloadType.Type.EmailMessage)
                };
                await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessNotification, payload, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Publisher::PublishEmailMessageAsync", ex, context);
                throw;
            }
        }


        public static async Task PublishPushMessageAsync(string accountID, MessageContent content, ILambdaContext context)
        {
            try
            {
                PushMessageRequest request = new PushMessageRequest()
                {
                    Message = content.Message,
                    Subject = content.Subject,
                };

                await BaseLambdaClient.InvokeAsync("scanpay_push_message", JsonConvert.SerializeObject(request), context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Publisher::PublishPushMessageAsync", ex, context);
                throw;
            }
        }

        public static async Task PublishTemplateMessageAsync(string accountID, string templateName, string subject, Dictionary<string, object> tokenKeyValues, List<MessageTag> tags, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(templateName))
                {
                    MessageContent content = new MessageContent()
                    {
                        Subject = subject,
                        TemplateName = templateName,
                        TokenKeyValues = tokenKeyValues
                    };

                    await Publisher.PublishMessageAsync(accountID, content, tags, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("BaseLambdaClient::SendTemplateMessageAsync", ex, context);
                throw;
            }
        }
    }
}
