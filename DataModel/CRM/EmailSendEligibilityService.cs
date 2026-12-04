using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model;

public enum EmailMessageCategory { Marketing, Transactional }

public sealed record EmailSendEligibilityResult(bool IsAllowed, string SuppressionReason,
    string SuppressionScope, string Source, DateTime EvaluatedAtUtc);

/// <summary>Uncached, consistent checks against the existing suppression table.</summary>
public sealed class EmailSendEligibilityService
{
    private readonly IAmazonDynamoDB client;
    private readonly string environment;
    public EmailSendEligibilityService(IAmazonDynamoDB client, string environment)
    {
        this.client = client;
        this.environment = EnvironmentName(environment);
    }

    public static string EnvironmentName(string value) => value?.ToLowerInvariant() switch
    {
        "prod" or "gany_prod" => "prod",
        "dev" or "gany_dev" or "development" => "dev",
        _ => throw new InvalidOperationException("Email suppression environment must be explicit.")
    };

    public static string Normalize(string value)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed) || trimmed.Length > 254 || trimmed.Contains('\r') || trimmed.Contains('\n') ||
            !MailAddress.TryCreate(trimmed, out var parsed) || parsed.Address != trimmed)
            throw new ArgumentException("A single email address is required.");
        // Preserve dots and plus-addressing; do not guess provider-specific aliases.
        return trimmed.ToLowerInvariant();
    }

    public string Key(string email, string organization = "", string category = "")
    {
        // Colons cannot collide with an unquoted mailbox local part; preserve legacy PROD address keys.
        string prefix = environment == "prod" ? "" : "dev::";
        if (string.IsNullOrEmpty(organization)) return prefix + Normalize(email);
        return prefix + "org::" + Uri.EscapeDataString(organization) + "::" +
            Uri.EscapeDataString(category ?? "") + "::" + Normalize(email);
    }

    private async Task<Dictionary<string, AttributeValue>> Read(string key, CancellationToken cancellationToken) =>
        (await client.GetItemAsync(new GetItemRequest
        {
            TableName = "EmailSuppressionList", ConsistentRead = true,
            Key = new() { ["Email"] = new AttributeValue(key) }
        }, cancellationToken)).Item;

    public async Task<EmailSendEligibilityResult> CanSendAsync(string organizationId, string recipientEmail,
        EmailMessageCategory category, CancellationToken cancellationToken = default, string subscriptionCategory = "")
    {
        string email = Normalize(recipientEmail);
        var keys = new List<(string Key, string Scope)> { (Key(email), "global") };
        if (category == EmailMessageCategory.Marketing && !string.IsNullOrWhiteSpace(organizationId))
        {
            keys.Add((Key(email, organizationId), "organization"));
            if (!string.IsNullOrWhiteSpace(subscriptionCategory))
                keys.Add((Key(email, organizationId, subscriptionCategory), "subscription_category"));
        }
        foreach (var entry in keys)
        {
            // Exceptions deliberately propagate: an outage is not permission to send.
            var item = await Read(entry.Key, cancellationToken);
            if (item == null || item.Count == 0) continue;
            string reason = EffectiveReason(item, category);
            if (reason != "") return new(false, reason, entry.Scope, item.GetValueOrDefault("Source")?.S ?? "application", DateTime.UtcNow);
        }
        if (category == EmailMessageCategory.Marketing && !string.IsNullOrWhiteSpace(organizationId))
        {
            var pause = await Read(environment + "|pause|" + Uri.EscapeDataString(organizationId), cancellationToken);
            if (pause?.GetValueOrDefault("IsActive")?.BOOL == true)
                return new(false, "organization_paused", "organization", "policy", DateTime.UtcNow);
        }
        return new(true, "", "", "application", DateTime.UtcNow);
    }

    public static string EffectiveReason(Dictionary<string, AttributeValue> item, EmailMessageCategory category)
    {
        // Safety flags cannot be cleared by a stale contact import or legacy Reason update.
        if (item.GetValueOrDefault("HardBounce")?.BOOL == true) return "hard_bounce";
        if (item.GetValueOrDefault("SpamComplaint")?.BOOL == true) return "spam_complaint";
        if (item.TryGetValue("IsActive", out var active) && active.BOOL == false) return "";
        string reason = (item.GetValueOrDefault("Reason")?.S ?? "manual_suppression").Replace('-', '_').ToLowerInvariant();
        if (category == EmailMessageCategory.Transactional && (reason == "unsubscribe" || reason == "unsubscribed")) return "";
        return reason;
    }

    public async Task SuppressAsync(string email, string reason, DateTime occurredUtc, string messageID,
        string organization = "", string subscriptionCategory = "", CancellationToken cancellationToken = default, string source = "SES")
    {
        if (reason != "spam_complaint" && reason != "hard_bounce" && reason != "unsubscribe" && reason != "policy_suppression")
            throw new ArgumentException("Unsupported automatic suppression reason.");
        if (reason == "unsubscribe" && string.IsNullOrWhiteSpace(organization))
            throw new ArgumentException("Unsubscribe requires a trusted organization.");
        if (reason != "unsubscribe" && !string.IsNullOrEmpty(organization))
            throw new ArgumentException("Provider safety suppressions must be global.");
        var names = new Dictionary<string, string> { ["#reason"] = "Reason", ["#source"] = "Source" };
        var values = new Dictionary<string, AttributeValue>
        {
            [":reason"] = new(reason), [":source"] = new(source), [":active"] = new() { BOOL = true },
            [":occurred"] = new(occurredUtc.ToUniversalTime().ToString("O")), [":now"] = new(DateTime.UtcNow.ToString("O")),
            [":message"] = new(messageID ?? ""), [":scope"] = new(string.IsNullOrEmpty(organization) ? "global" :
                string.IsNullOrEmpty(subscriptionCategory) ? "organization" : "subscription_category")
        };
        string update = "SET #reason = if_not_exists(#reason, :reason), #source = :source, IsActive = :active, " +
            "CreateDate = if_not_exists(CreateDate, :occurred), LastUpdate = :now, RelatedMessageID = :message, SuppressionScope = :scope";
        if (reason == "spam_complaint") update += ", SpamComplaint = :active";
        if (reason == "hard_bounce") update += ", HardBounce = :active";
        await client.UpdateItemAsync(new UpdateItemRequest
        {
            TableName = "EmailSuppressionList", Key = new() { ["Email"] = new(Key(email, organization, subscriptionCategory)) },
            UpdateExpression = update, ExpressionAttributeNames = names, ExpressionAttributeValues = values
        }, cancellationToken);
    }

    public static async Task<EmailSendEligibilityResult> EvaluateAsync(string organization, string email,
        EmailMessageCategory category, ILambdaContext context)
    {
        using var client = DbCRUD<EmailSuppressionListDb>.DBClient(context);
        return await new EmailSendEligibilityService(client, AWSBaseClass.GetAlias(context)).CanSendAsync(organization, email, category);
    }

    public async Task AcquireMarketingPermitAsync(string organization, int maximumPerSecond,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(organization) || maximumPerSecond < 1 || maximumPerSecond > 1000)
            throw new ArgumentException("Organization and a marketing rate between 1 and 1000 are required.");
        var key = new Dictionary<string, AttributeValue>
        {
            ["Email"] = new(environment + "|rate|" + Uri.EscapeDataString(organization))
        };
        // One bounded record per organization, shared by all sending Lambda instances.
        for (int attempt = 0; attempt < 30; attempt++)
        {
            string second = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            var names = new Dictionary<string, string> { ["#window"] = "RateWindow", ["#count"] = "RateCount" };
            var values = new Dictionary<string, AttributeValue> { [":window"] = new() { N = second }, [":one"] = new() { N = "1" } };
            try
            {
                await client.UpdateItemAsync(new UpdateItemRequest { TableName = "EmailSuppressionList", Key = key,
                    UpdateExpression = "SET #window = :window, #count = :one",
                    ConditionExpression = "attribute_not_exists(#window) OR #window < :window",
                    ExpressionAttributeNames = names, ExpressionAttributeValues = values }, cancellationToken);
                return;
            }
            catch (ConditionalCheckFailedException) { }
            values[":limit"] = new() { N = maximumPerSecond.ToString() };
            try
            {
                await client.UpdateItemAsync(new UpdateItemRequest { TableName = "EmailSuppressionList", Key = key,
                    UpdateExpression = "ADD #count :one", ConditionExpression = "#window = :window AND #count < :limit",
                    ExpressionAttributeNames = names, ExpressionAttributeValues = values }, cancellationToken);
                return;
            }
            catch (ConditionalCheckFailedException) { await Task.Delay(100, cancellationToken); }
        }
        throw new TimeoutException("Organization marketing rate limit reached before sending.");
    }

    public static async Task WaitForMarketingPermitAsync(string organization, ILambdaContext context)
    {
        int limit = int.TryParse(Environment.GetEnvironmentVariable("EMAIL_MARKETING_MAX_PER_SECOND"), out var configured) ? configured : 10;
        using var client = DbCRUD<EmailSuppressionListDb>.DBClient(context);
        await new EmailSendEligibilityService(client, AWSBaseClass.GetAlias(context)).AcquireMarketingPermitAsync(organization, limit);
    }
}
