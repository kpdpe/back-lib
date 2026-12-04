using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.File.Model
{
    public static class GeneratedImageAttachment
    {
        public static bool CanReplace(string current, string fallback) =>
            string.IsNullOrWhiteSpace(current) || current == fallback;

        // Upload to a separate key, then conditionally replace the default. A concurrent
        // user upload must never have its file or database reference overwritten.
        public static async Task<bool> AttachAsync<T>(string table, string key, string id, string accountID,
            string current, string fallback, string imageType, string recommendationID, string uri, ILambdaContext context)
        {
            if (!CanReplace(current, fallback) || string.IsNullOrWhiteSpace(uri)) return false;
            var url = await FileOperation.UploadChannelImageAsync(accountID, imageType,
                id + "-generated-" + recommendationID, "", uri, context);
            if (string.IsNullOrWhiteSpace(url)) return false;
            try
            {
                await DbCRUD<T>.UpdateAsync(new UpdateItemRequest {
                    TableName = table,
                    Key = new Dictionary<string, AttributeValue> { [key] = new AttributeValue(id) },
                    UpdateExpression = "SET ImageUrl = :url",
                    ConditionExpression = "AccountID = :owner AND (attribute_not_exists(ImageUrl) OR ImageUrl = :old)",
                    ExpressionAttributeValues = new Dictionary<string, AttributeValue> {
                        [":url"] = new AttributeValue(url), [":owner"] = new AttributeValue(accountID),
                        [":old"] = new AttributeValue(current ?? "") }
                }, context);
                return true;
            }
            catch (ConditionalCheckFailedException) { return false; }
        }
    }
}
