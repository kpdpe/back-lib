using Amazon;
using Amazon.DynamoDBv2.DataModel;
using Amazon.Lambda.Core;
using Amazon.SQS;
using Amazon.SQS.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.Aws.DynamoDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Queue.Model
{
    public class QueueOperation : BaseLambdaClass
    {
        protected static AmazonSQSConfig GetQueueConfig(ILambdaContext context)
        {
            return new AmazonSQSConfig()
            {
                RegionEndpoint = FormatValue.NotNull(context) ? RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context)) : RegionEndpoint.USEast1,
                ServiceURL = FormatValue.NotNull(context) ? $"http://sqs.{AWSBaseClass.GetRegion(context)}.amazonaws.com" : $"http://sqs.us-east-1.amazonaws.com"
            };
        }

        public static async Task PutMessageOnQueueAsync(string queueUrl, string payloadJson, ILambdaContext context)
        {
            if (FormatValue.EmptyValue(payloadJson))
            {
                throw ResponseStatusFactory.BadRequest("Payload cannot be empty.");
            }

            if (FormatValue.EmptyValue(queueUrl))
            {
                throw ResponseStatusFactory.BadRequest("Queue URL cannot be empty.");
            }

            try
            {
                QueuePayload payload = JsonConvert.DeserializeObject<QueuePayload>(payloadJson);

                bool isFifo =
                    queueUrl.EndsWith(".fifo", StringComparison.OrdinalIgnoreCase) ||
                    (payload.QueueName?.EndsWith(".fifo", StringComparison.OrdinalIgnoreCase) ?? false);

                var messageRequest = new SendMessageRequest()
                {
                    QueueUrl = queueUrl,
                    MessageBody = payloadJson
                };

                if (isFifo)
                {
                    if (string.IsNullOrWhiteSpace(payload.MessageGroupId))
                        throw ResponseStatusFactory.BadRequest("FIFO queue requires MessageGroupId.");

                    messageRequest.MessageGroupId = payload.MessageGroupId;

                    if (string.IsNullOrWhiteSpace(payload.MessageDeduplicationId))
                        throw ResponseStatusFactory.BadRequest("FIFO queue requires MessageDeduplicationId (for safe retry dedup).");

                    // Required unless ContentBasedDeduplication is enabled on the queue
                    messageRequest.MessageDeduplicationId = payload.MessageDeduplicationId;
                }

                AmazonSQSClient client = new AmazonSQSClient(GetQueueConfig(context));
                SendMessageResponse sendMessageResponse = await client.SendMessageAsync(messageRequest);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"QueueOperation::PutMessageOnQueue", ex, context);
                throw;
            }
        }
    }
}
