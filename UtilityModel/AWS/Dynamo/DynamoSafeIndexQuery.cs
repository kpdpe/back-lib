using Amazon.Lambda.Core;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Utility.Model
{
    public static class DynamoSafeIndexQuery
    {
        public static async Task<List<T>> QueryStringIndexAsync<T>(
            string indexName,
            string keyName,
            string keyValue,
            Func<string, Task<List<T>>> queryFunc,
            ILambdaContext? context = null,
            string? contextInfo = null,
            EmptyIndexKeyBehavior emptyBehavior = EmptyIndexKeyBehavior.Skip)
        {
            var normalized = DynamoIndexKeyGuard.NormalizeString(keyValue);

            if (normalized == null)
            {
                var message =
                    $"Cannot query DynamoDB index '{indexName}' because key '{keyName}' is null or empty. {contextInfo}";

                context?.Logger.LogLine($"[DynamoSafeIndexQuery] {message}");

                if (emptyBehavior == EmptyIndexKeyBehavior.BadRequest)
                    throw ResponseStatusFactory.BadRequest(message);

                if (emptyBehavior == EmptyIndexKeyBehavior.Throw)
                    throw new InvalidOperationException(message);

                return new List<T>();
            }

            return await queryFunc(normalized);
        }

        public static async Task<T?> QuerySingleStringIndexAsync<T>(
            string indexName,
            string keyName,
            string keyValue,
            Func<string, Task<T>> queryFunc,
            ILambdaContext? context = null,
            string? contextInfo = null,
            EmptyIndexKeyBehavior emptyBehavior = EmptyIndexKeyBehavior.Skip)
        {
            var normalized = DynamoIndexKeyGuard.NormalizeString(keyValue);

            if (normalized == null)
            {
                var message =
                    $"Cannot query DynamoDB index '{indexName}' because key '{keyName}' is null or empty. {contextInfo}";

                context?.Logger.LogLine($"[DynamoSafeIndexQuery] {message}");

                if (emptyBehavior == EmptyIndexKeyBehavior.BadRequest)
                    throw ResponseStatusFactory.BadRequest(message);

                if (emptyBehavior == EmptyIndexKeyBehavior.Throw)
                    throw new InvalidOperationException(message);

                return default;
            }

            return await queryFunc(normalized);
        }
    }
}
