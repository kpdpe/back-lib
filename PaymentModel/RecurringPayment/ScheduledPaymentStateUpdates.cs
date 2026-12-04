using Amazon.DynamoDBv2.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.Payment.Model
{
    public static class ScheduledPaymentStateUpdates
    {
        public static bool IsTerminal(string status) =>
            status == "succeeded" || status == "success" || status == "failed" ||
            status == "fail" || status == "canceled" || status == "cancelled";

        // Only reclaim an unsubmitted occurrence. Holds and terminal states
        // are deliberately excluded. An in-flight payment always needs an expired
        // lease; a legacy scheduled/pending row may have a missing/null expiry.
        public static UpdateItemRequest Claim(string id, string leaseId, DateTime now)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(leaseId))
                throw new ArgumentException("Transaction and lease IDs are required.");
            string Empty(string field) => $"(attribute_not_exists({field}) OR attribute_type({field}, :nullType) OR {field} = :empty OR {field} = :blank)";
            return new UpdateItemRequest
            {
                TableName = "SchedulePaymentTransaction",
                Key = new() { ["SchedulePaymentTransactionID"] = new AttributeValue(id) },
                ConditionExpression = "attribute_exists(SchedulePaymentTransactionID) AND " +
                    Empty("TransactionID") + " AND " + Empty("xReference") + " AND " +
                    "(#status IN (:scheduled, :pending, :failed) OR #status = :processing) AND " +
                    "(#expires <= :now OR (#status <> :processing AND (" + Empty("#lease") +
                    " OR attribute_not_exists(#expires) OR attribute_type(#expires, :nullType))))",
                UpdateExpression = "SET ProcessingLeaseID = :lease, ProcessingStartedDate = :now, " +
                    "ProcessingExpireDate = :expires, #status = :processing, LastUpdate = :now",
                ExpressionAttributeNames = new() { ["#status"] = "StatusState", ["#lease"] = "ProcessingLeaseID", ["#expires"] = "ProcessingExpireDate" },
                ExpressionAttributeValues = new()
                {
                    [":empty"] = new AttributeValue(DefaultValue.EMPTY_STRING), [":blank"] = new AttributeValue(""),
                    [":nullType"] = new AttributeValue("NULL"), [":lease"] = new AttributeValue(leaseId),
                    [":now"] = new AttributeValue(now.ToString("O")), [":expires"] = new AttributeValue(now.AddMinutes(15).ToString("O")),
                    [":scheduled"] = new AttributeValue("scheduled"), [":pending"] = new AttributeValue("pending"),
                    [":failed"] = new AttributeValue("failed"), [":processing"] = new AttributeValue("processing")
                }
            };
        }

        public static UpdateItemRequest Processing(string id, string transactionID, string reference, string reason)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(transactionID))
                throw new ArgumentException("Scheduled payment and transaction IDs are required.");
            return new UpdateItemRequest
            {
                TableName = "SchedulePaymentTransaction",
                Key = new Dictionary<string, AttributeValue> { ["SchedulePaymentTransactionID"] = new AttributeValue(id) },
                ConditionExpression = "attribute_exists(SchedulePaymentTransactionID) AND " +
                    "#status IN (:scheduled, :pending, :processing) AND " +
                    "(attribute_not_exists(TransactionID) OR attribute_type(TransactionID, :nullType) OR " +
                    "TransactionID = :empty OR TransactionID = :blank OR TransactionID = :tx)",
                UpdateExpression = "SET TransactionID = :tx, xReference = :reference, #status = :processing, " +
                    "StatusReason = :reason, ProcessedDate = :null, ProcessingCompletedDate = :now, " +
                    "ProcessingLeaseID = :empty, ProcessingExpireDate = :null, LastUpdate = :now",
                ExpressionAttributeNames = new Dictionary<string, string> { ["#status"] = "StatusState" },
                ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                {
                    [":scheduled"] = new AttributeValue("scheduled"), [":pending"] = new AttributeValue("pending"),
                    [":processing"] = new AttributeValue("processing"), [":tx"] = new AttributeValue(transactionID),
                    [":reference"] = new AttributeValue(reference ?? DefaultValue.EMPTY_STRING),
                    [":reason"] = new AttributeValue(reason ?? DefaultValue.EMPTY_STRING),
                    [":empty"] = new AttributeValue(DefaultValue.EMPTY_STRING), [":blank"] = new AttributeValue(""),
                    [":null"] = new AttributeValue { NULL = true }, [":nullType"] = new AttributeValue("NULL"),
                    [":now"] = new AttributeValue(DateTime.UtcNow.ToString("O"))
                }
            };
        }
    }
}
