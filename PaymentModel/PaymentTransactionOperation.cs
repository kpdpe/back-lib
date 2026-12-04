using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Reflection;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Payment.Model
{
    public static class PaymentTransactionOperation
    {
        public static async Task<bool> TryCreateProcessingAsync(
            PaymentTransactionDb db,
            ILambdaContext context)
        {
            if (FormatValue.IsNull(db))
            {
                throw ResponseStatusFactory.BadRequest("PaymentTransactionDb is required.");
            }

            if (FormatValue.EmptyValue(db.TransactionID))
            {
                throw ResponseStatusFactory.BadRequest("TransactionID is required.");
            }

            db.CreateDate = DateTime.UtcNow;
            db.LastUpdate = DateTime.UtcNow;
            db.StatusState = TransactionStatus.StatusToString(TransactionStatus.Status.Pending);

            using AmazonDynamoDBClient client = CreateDynamoClient();
            string tableName = GetTableName<PaymentTransactionDb>();

            var doc = new Document
            {
                ["TransactionID"] = db.TransactionID ?? "",
                ["TransactionType"] = db.TransactionType ?? "",
                ["TransactionTypeID"] = db.TransactionTypeID ?? "",
                ["EntryType"] = db.EntryType ?? "",
                ["CreateDate"] = db.CreateDate,
                ["PayeeAccountID"] = db.PayeeAccountID ?? "",
                ["PayerAccountID"] = db.PayerAccountID ?? "",
                ["PayerEmail"] = db.PayerEmail ?? "",
                ["PaymentMethod"] = db.PaymentMethod ?? "",
                ["PaymentSource"] = db.PaymentSource ?? "",
                ["TotalAmount"] = db.TotalAmount,
                ["PaymentAmount"] = db.PaymentAmount,
                ["FeeAmount"] = db.FeeAmount,
                ["FeeType"] = db.FeeType ?? "",
                ["YearMonth"] = db.YearMonth ?? "",
                ["Year"] = db.Year ?? "",
                ["Runway"] = db.Runway ?? "",
                ["ReferenceID"] = db.ReferenceID ?? "",
                ["Notes"] = db.Notes ?? "",
                ["StatusState"] = db.StatusState ?? "",
                ["LastUpdate"] = db.LastUpdate,
                ["PaymentRecord"] = db.PaymentRecord ?? ""
            };

            try
            {
                await client.PutItemAsync(new PutItemRequest
                {
                    TableName = tableName,
                    Item = doc.ToAttributeMap(),
                    ConditionExpression = "attribute_not_exists(TransactionID)"
                });

                return true;
            }
            catch (ConditionalCheckFailedException)
            {
                return false;
            }
        }

        public static async Task<PaymentTransactionDb> GetAsync(
            string transactionID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(transactionID))
            {
                return null;
            }

            return await DbCRUD<PaymentTransactionDb>.ReadAsync(transactionID, context);
        }

        public static async Task MarkSucceededAsync(
            string transactionID,
            string referenceID,
            string paymentSource,
            PaymentTransactionRecord record,
            ILambdaContext context)
        {
            PaymentTransactionDb db = await GetAsync(transactionID, context);
            if (FormatValue.IsNull(db))
            {
                throw ResponseStatusFactory.BadRequest($"PaymentTransaction not found. TransactionID-{transactionID}");
            }

            db.StatusState = TransactionStatus.StatusToString(TransactionStatus.Status.Paid);
            db.ReferenceID = referenceID ?? "";
            db.PaymentSource = paymentSource ?? "";
            db.PaymentRecord = JsonConvert.SerializeObject(record ?? new PaymentTransactionRecord());
            db.Notes = "";
            db.LastUpdate = DateTime.UtcNow;

            await DbCRUD<PaymentTransactionDb>.UpdateAsync(db, context);
        }

        public static async Task MarkFailedAsync(
            string transactionID,
            string message,
            ILambdaContext context)
        {
            PaymentTransactionDb db = await GetAsync(transactionID, context);
            if (FormatValue.IsNull(db))
            {
                return;
            }

            db.StatusState = TransactionStatus.StatusToString(TransactionStatus.Status.Failed);
            db.Notes = message ?? "";
            db.LastUpdate = DateTime.UtcNow;

            await DbCRUD<PaymentTransactionDb>.UpdateAsync(db, context);
        }

        public static PaymentTransactionRecord GetSavedRecord(PaymentTransactionDb db)
        {
            if (FormatValue.IsNull(db) || FormatValue.EmptyValue(db.PaymentRecord))
            {
                return null;
            }

            try
            {
                return JsonConvert.DeserializeObject<PaymentTransactionRecord>(db.PaymentRecord);
            }
            catch
            {
                return null;
            }
        }

        private static AmazonDynamoDBClient CreateDynamoClient()
        {
            string regionName =
                Environment.GetEnvironmentVariable("AWS_REGION") ??
                Environment.GetEnvironmentVariable("AWS_DEFAULT_REGION") ??
                "us-east-1";

            return new AmazonDynamoDBClient(RegionEndpoint.GetBySystemName(regionName));
        }

        private static string GetTableName<T>()
        {
            Type type = typeof(T);

            AliasAttribute alias = type.GetCustomAttribute<AliasAttribute>();
            if (alias != null && FormatValue.NotEmptyValue(alias.Name))
            {
                return alias.Name;
            }

            return type.Name;
        }
    }
}