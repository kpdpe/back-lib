using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

public static class ReferralCommissionQuery
{
    public static async Task<ReferralCommissionDb> GetBySourceTransactionIDAsync(
        string sourceTransactionID,
        string referrerAccountID,
        ILambdaContext context)
    {
        const string operation = "ReferralCommissionQuery.GetBySourceTransactionIDAsync";

        if (string.IsNullOrWhiteSpace(sourceTransactionID))
        {
            Logger.Info($"{operation}: sourceTransactionID is empty. Skipping query.", context);
            return null;
        }

        if (string.IsNullOrWhiteSpace(referrerAccountID))
        {
            Logger.Info($"{operation}: referrerAccountID is empty. Skipping query.", context);
            return null;
        }

        string runway = AWSBaseClass.GetAlias(context);

        if (string.IsNullOrWhiteSpace(runway))
        {
            Logger.Info($"{operation}: runway is empty. Skipping query.", context);
            return null;
        }

        sourceTransactionID = sourceTransactionID.Trim();
        referrerAccountID = referrerAccountID.Trim();
        runway = runway.Trim();

        Logger.Info(
            $"{operation}: USING RAW DYNAMODB QUERY. " +
            $"SourceTransactionID={sourceTransactionID}, ReferrerAccountID={referrerAccountID}, Runway={runway}",
            context);

        using var client = new AmazonDynamoDBClient();

        var request = new QueryRequest
        {
            TableName = "ReferralCommission",
            IndexName = "SourceTransactionID-index",

            KeyConditionExpression = "#sourceTransactionID = :sourceTransactionID",

            FilterExpression = "#referrerAccountID = :referrerAccountID AND #runway = :runway",

            ExpressionAttributeNames = new Dictionary<string, string>
            {
                ["#sourceTransactionID"] = "SourceTransactionID",
                ["#referrerAccountID"] = "ReferrerAccountID",
                ["#runway"] = "Runway"
            },

            ExpressionAttributeValues = new Dictionary<string, AttributeValue>
            {
                [":sourceTransactionID"] = new AttributeValue { S = sourceTransactionID },
                [":referrerAccountID"] = new AttributeValue { S = referrerAccountID },
                [":runway"] = new AttributeValue { S = runway }
            },

            Limit = 1
        };

        QueryResponse response = await client.QueryAsync(request);

        if (response?.Items == null || response.Items.Count == 0)
        {
            Logger.Info($"{operation}: No matching commission found.", context);
            return null;
        }

        return MapReferralCommission(response.Items.First());
    }

    private static ReferralCommissionDb MapReferralCommission(
        Dictionary<string, AttributeValue> item)
    {
        return new ReferralCommissionDb
        {
            CommissionID = GetS(item, "CommissionID"),
            SourceTransactionID = GetS(item, "SourceTransactionID"),
            ReferrerAccountID = GetS(item, "ReferrerAccountID"),
            RefereeAccountID = GetS(item, "RefereeAccountID"),
            Runway = GetS(item, "Runway"),

            ProgramID = GetS(item, "ProgramID"),
            ProgramName = GetS(item, "ProgramName"),
            ReferralCode = GetS(item, "ReferralCode"),

            CommissionType = GetS(item, "CommissionType"),
            Status = GetS(item, "Status"),
            Currency = GetS(item, "Currency"),

            SourceTransactionType = GetS(item, "SourceTransactionType"),
            SourceTransactionTypeID = GetS(item, "SourceTransactionTypeID"),

            CommissionAmount = GetDecimal(item, "CommissionAmount"),

            EarnedDate = GetDateTimeOrMin(item, "EarnedDate"),
            AvailableDate = GetDateTimeOrMin(item, "AvailableDate"),
            CreateDate = GetDateTimeOrMin(item, "CreateDate")
        };
    }

    private static string GetS(
        Dictionary<string, AttributeValue> item,
        string name)
    {
        if (!item.TryGetValue(name, out AttributeValue value))
            return null;

        return value.S;
    }

    private static decimal GetDecimal(
        Dictionary<string, AttributeValue> item,
        string name)
    {
        if (!item.TryGetValue(name, out AttributeValue value))
            return 0m;

        if (string.IsNullOrWhiteSpace(value.N))
            return 0m;

        return decimal.TryParse(
            value.N,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            out decimal result)
                ? result
                : 0m;
    }

    private static DateTime GetDateTimeOrMin(
        Dictionary<string, AttributeValue> item,
        string name)
    {
        string value = GetS(item, name);

        if (string.IsNullOrWhiteSpace(value))
            return DateTime.MinValue;

        return DateTime.TryParse(value, out DateTime result)
            ? result
            : DateTime.MinValue;
    }
}