using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using System;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Utility.Model
{
    public enum EmptyIndexKeyBehavior
    {
        Skip,
        BadRequest,
        Throw
    }

    public static class DynamoIndexKeyGuard
    {
        public static bool HasStringValue(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        public static string? NormalizeString(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        public static bool TryNormalizeString(
            string? value,
            string indexName,
            string keyName,
            string contextInfo,
            ILambdaContext context,
            out string? normalized)
        {
            normalized = NormalizeString(value);

            if (normalized == null)
            {
                context?.Logger.LogLine(
                    $"[DynamoIndexKeyGuard] Skipping DynamoDB index query. " +
                    $"Index={indexName}, Key={keyName}, Reason=NullOrEmpty, Context={contextInfo}");

                return false;
            }

            return true;
        }

        public static string RequireString(
            string value,
            string indexName,
            string keyName,
            string? contextInfo = null)
        {
            var normalized = NormalizeString(value);

            if (normalized == null)
            {
                throw ResponseStatusFactory.BadRequest(
                    $"Cannot query DynamoDB index '{indexName}' because key '{keyName}' is null or empty. {contextInfo}");
            }

            return normalized;
        }
    }
}
