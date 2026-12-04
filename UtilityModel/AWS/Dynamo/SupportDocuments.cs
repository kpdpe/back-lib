using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
namespace ScanPay.Utility.Model;
public static class SupportDocuments {
    public static async Task<(IReadOnlyList<T> Items, string NextCursor)> QueryAsync<T>(IAmazonDynamoDB database, string table,
        string partition, string cursor, bool ascending, CancellationToken ct) {
        Dictionary<string, AttributeValue>? start = null;
        if (!string.IsNullOrEmpty(cursor))
        {
            try
            {
                if (cursor.Length > 4096) throw new FormatException();
                var values = JsonConvert.DeserializeObject<Dictionary<string, string>>(Encoding.UTF8.GetString(Convert.FromBase64String(cursor)))!;
                if (values.Count != 3 || values["support_partition"] != partition || !values.ContainsKey("pk") || !values.ContainsKey("support_order")) throw new FormatException();
                start = values.ToDictionary(pair => pair.Key, pair => new AttributeValue { S = pair.Value });
            }
            catch { throw new ArgumentException("Invalid continuation cursor."); }
        }
        var response = await database.QueryAsync(new QueryRequest
        {
            TableName = table, IndexName = "support-index", KeyConditionExpression = "support_partition = :partition",
            ExpressionAttributeValues = new() { [":partition"] = new() { S = partition } },
            ExclusiveStartKey = start, ScanIndexForward = ascending, Limit = 100
        }, ct);
        string next = response.LastEvaluatedKey?.Count > 0
            ? Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(response.LastEvaluatedKey.ToDictionary(pair => pair.Key, pair => pair.Value.S)))) : "";
        return ((response.Items ?? []).Select(item => JsonConvert.DeserializeObject<T>(item["document"].S)!).ToList(), next);

    }
    public static string NormalizeNote(string value) {
        value = (value ?? "").Trim();
        if (value.Length is < 1 or > 4000) throw new ArgumentException("Notes must contain 1–4000 characters.");
        if (value.Any(character => char.IsControl(character) && character != '\n' && character != '\r' && character != '\t'))
            throw new ArgumentException("Notes contain unsupported control characters.");
        return value;
    }
}
