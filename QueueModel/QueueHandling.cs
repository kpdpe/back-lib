using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public class QueueHandling: BaseLambdaClass
    {
        public QueueHandling(ILambdaContext context)
            : base(context)
        {
        }

        public QueueSettings Settings { get; set; } = new QueueSettings();

        public async Task PutMessageOnQueueAsync(string queueUrl, QueuePayload payload)
        {
            await QueueOperation.PutMessageOnQueueAsync(queueUrl, JsonConvert.SerializeObject(payload), _context);
#if false
            if (payload == null)
            {
                return;
            }

            if (FormatValue.EmptyValue(queueUrl))
            {
                return;
            }

            try
            {
                // tie the payload to the app and environment 
                payload.AppName = GetAliasApp(_context);
                payload.Runway = GetAlias(_context);

                PutOnMessageQueueRequest requestPut = new PutOnMessageQueueRequest()
                {
                    QueueUrl = queueUrl,
                    PayloadJson = JsonConvert.SerializeObject(payload)
                };

                InvokeResponse response = await InvokeAsync("scanpay_put_message_on_queue", JsonConvert.SerializeObject(requestPut), _context);
            }
            catch (Exception ex)
            {
                LogError("BaseLambdaClass::PutOnQueueAsync", ex.Message);
            }
#endif
        }

        public QueueSettings GetQueueSettings(bool useCache=true)
        {
            QueueSettings settings = null;
            try
            {
#if false
                InvokeResponse response = await InvokeAsync("scanpay_queue_settings", "",_context);
                if (FormatValue.NotNull(response))
                {
                    string settings = MemoryStreamToString(response.Payload);
                    if (FormatValue.NotEmptyValue(settings))
                    {
                        variables = JsonConvert.DeserializeObject<QueueSettings>(settings);
                    }
                }
#endif
                settings = AppConfigSettings.GetQueueSettings(_context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("QueueHandling::GetQueueSettingsAsync", ex, _context);
                throw;
            }

            return settings;
        }

        public static QueueSettings GetSettings(ILambdaContext context)
        {
            QueueHandling queue = new QueueHandling(context);
            return queue.GetQueueSettings();
        }

        public static async Task PutOnQueueAsync(string queueUrl, QueuePayload payload, ILambdaContext context)
        {
            QueueHandling queue = new QueueHandling(context);
            await queue.PutMessageOnQueueAsync(queueUrl, payload);
        }

        public static async Task PutOnQueueAsync(QueueName.Name name, QueuePayload payload, ILambdaContext context, bool useCache=true)
        {
            QueueHandling queue = new QueueHandling(context);
            QueueSettings settings = queue.GetQueueSettings(useCache);
            if (FormatValue.NotNull(settings))
            {
                string queueUrl = $"{settings.BaseQueueUrl}{QueueName.NameToString(name)}";
                await queue.PutMessageOnQueueAsync(queueUrl, payload);
            }
        }
    }
}
