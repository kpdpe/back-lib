using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataModel.Model
{
    public static class CriticalErrorRepository
    {
        public static async Task UpsertGroupedAsync(CriticalErrorEvent evt, ILambdaContext context)
        {
            if (evt == null) throw ResponseStatusFactory.BadRequest(nameof(evt));

            string errorHash = CriticalErrorHash.Build(evt);
            string id = $"ERR#{errorHash}";
            DateTime now = evt.TimestampUtc == default ? DateTime.UtcNow : evt.TimestampUtc;
            long ttl = DateTimeOffset.UtcNow.AddDays(30).ToUnixTimeSeconds();


            CriticalErrorDb? existing = null;

            try
            {
                existing = await DbCRUD<CriticalErrorDb>.ReadAsync(id, context);
            }
            catch (Exception ex)
            {
                Logger.Error("CriticalErrorRepository::UpsertGroupedAsync::ReadAsync", ex, context);
            }

            if (existing == null)
            {
                var item = new CriticalErrorDb
                {
                    CriticalErrorID = id,
                    ErrorHash = errorHash,
                    FirstSeenUtc = now,
                    LastSeenUtc = now,
                    Count = 1,
                    EventType = evt.EventType ?? "CriticalError",
                    Environment = evt.Environment ?? "",
                    ServiceName = evt.ServiceName ?? "",
                    LambdaName = evt.LambdaName ?? "",
                    AwsRequestID = evt.AwsRequestID ?? "",
                    Operation = evt.Operation ?? "",
                    ExceptionType = evt.ExceptionType ?? "",
                    ExceptionMessage = evt.ExceptionMessage ?? "",
                    StackTrace = evt.StackTrace ?? "",
                    CorrelationID = evt.CorrelationID ?? "",
                    AccountID = evt.AccountID ?? "",
                    Data = evt.Data ?? new Dictionary<string, string>(),
                    ExpiresAt = ttl,
                    ServiceKey = $"SVC#{evt.Environment}#{evt.ServiceName}",
                    LastSeenUtcSort = now.ToString("o")
                };

                await DbCRUD<CriticalErrorDb>.PutAsync(item, context);
                return;
            }

            existing.LastSeenUtc = now;
            existing.LastSeenUtcSort = now.ToString("o");
            existing.Count += 1;
            existing.LambdaName = evt.LambdaName ?? existing.LambdaName;
            existing.AwsRequestID = evt.AwsRequestID ?? existing.AwsRequestID;
            existing.ExceptionMessage = evt.ExceptionMessage ?? existing.ExceptionMessage;
            existing.StackTrace = evt.StackTrace ?? existing.StackTrace;
            existing.CorrelationID = evt.CorrelationID ?? existing.CorrelationID;
            existing.AccountID = evt.AccountID ?? existing.AccountID;
            existing.Data = evt.Data ?? existing.Data;
            existing.ExpiresAt = ttl;

            await DbCRUD<CriticalErrorDb>.PutAsync(existing, context);
        }

        public static async Task InsertOccurrenceAsync(CentralizeLoggingEvent evt, ILambdaContext context)
        {
            string errorHash = CriticalErrorHash.Build(evt);
            long ttl = DateTimeOffset.UtcNow.AddDays(14).ToUnixTimeSeconds();
            DateTime now = evt.TimestampUtc == default ? DateTime.UtcNow : evt.TimestampUtc;

            var item = new CriticalErrorOccurrenceDb
            {
                CriticalErrorOccurrenceID = $"OCC#{Guid.NewGuid():N}",
                ErrorHash = errorHash,
                TimestampUtc = now,
                Environment = evt.Environment ?? "",
                ServiceName = evt.ServiceName ?? "",
                LambdaName = evt.LambdaName ?? "",
                Operation = evt.Operation ?? "",
                ExceptionType = evt.ExceptionType ?? "",
                ExceptionMessage = evt.ExceptionMessage ?? "",
                CorrelationID = evt.CorrelationID ?? "",
                AccountID = evt.AccountID ?? "",
                Data = evt.Data ?? new Dictionary<string, string>(),
                ExpiresAt = ttl
            };

            await DbCRUD<CriticalErrorOccurrenceDb>.PutAsync(item, context);
        }
    }
}
