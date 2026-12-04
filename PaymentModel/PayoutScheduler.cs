using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Queue.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ScanPay.Payment.Model
{
    public class PayoutScheduler: BaseLambdaClass
    {
        public PayoutScheduler(ILambdaContext context)
           : base(context)
        {
        }

        public static async Task<List<ProcessBraintreePayoutRequest>> PrepareSchedulePayoutAsync(ILambdaContext context)
        {
            List<ProcessBraintreePayoutRequest> schedulePayoutList = new List<ProcessBraintreePayoutRequest>();
            // accounID is a secondary index - use it and look for schedukePaymentID to delete it
            try
        {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_PayoutStatusState", new AttributeValue(TransactionStatus.StatusToString(TransactionStatus.Status.Scheduled)));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "TransactionAmount",
                    IndexName = "PayoutStatusState-index",
                    KeyConditionExpression = "PayoutStatusState = :v_PayoutStatusState",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<TransactionAmountDb> transactions = DbCRUD<TransactionAmountDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(transactions))
                {
                    string runway = GetAlias(context);
                    List<TransactionAmountDb> dbItems = await transactions.ToListAsync();

                    DateOnly date = DateOnly.FromDateTime(DateTime.UtcNow);

                    foreach (TransactionAmountDb dbItem in dbItems)
                    {
                        DateOnly payoutDate = DateOnly.FromDateTime(dbItem.PayoutDate.Value);
                        if (FormatValue.IsEqual(runway, dbItem.Runway) && (payoutDate >= date))
                        {
                            // put on processing queue so it can be processed
                            ProcessBraintreePayoutRequest data = new ProcessBraintreePayoutRequest()
                            {
                                TransactionID = dbItem.TransactionID
                            };

                            QueuePayload payload = new QueuePayload()
                            {
                                QueueName = QueueName.NameToString(QueueName.Name.ProcessPayment),
                                AppName = AWSBaseClass.GetAliasApp(context),
                                Runway = AWSBaseClass.GetAlias(context),
                                Data = JsonConvert.SerializeObject(data),
                                Type = PayloadType.TypeToString(PayloadType.Type.ProcessBraintreePayout)
                            };

                            await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessPayment, payload, context);
                            schedulePayoutList.Add(data);

                            // mark as processing
                            await DbCRUD<TransactionAmountDb>.UpdateAsync(dbItem.TransactionID, context, put: () => new TransactionAmountDb
                            {
                                PayoutStatusState = TransactionStatus.StatusToString(TransactionStatus.Status.Processing),
                                LastUpdate = DefaultValue.UtcNow()
                            });

                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PayoutScheduler::PrepareSchedulePayoutAsync", ex, context);
                throw;
            }

            return schedulePayoutList;
        }

    }
}
