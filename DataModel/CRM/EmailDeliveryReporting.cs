using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model;

public static class EmailDeliveryReporting
{
    // Independent bounded issue pages. Every page rechecks tenant scope.
    public static async Task<object> ReadIssuesAsync(string organizationID, string month, string eventType,
        string cursor, ILambdaContext context)
    {
        if (string.IsNullOrWhiteSpace(organizationID)) throw new ArgumentException("Organization is required.");
        if (!DateTime.TryParseExact(month, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
            throw new ArgumentException("A yyyy-MM month is required.");
        string environment = EmailSendEligibilityService.EnvironmentName(AWSBaseClass.GetAlias(context));
        string scope = environment + "|" + organizationID;
        string table = EmailOperationalConfiguration.Get(context, "EMAIL_DELIVERY_EVENT_TABLE");
        if (string.IsNullOrWhiteSpace(table)) throw new InvalidOperationException("Email reporting is not configured.");
        using var client = DbCRUD<EmailSuppressionListDb>.DBClient(context);
        var organization = await DbCRUD<OrganizationDb>.ReadConsistentAsync(organizationID, context, client);
        if (string.IsNullOrWhiteSpace(organization?.GeoInfo?.TimeZoneName))
            throw new InvalidOperationException("Configure the organization's time zone before viewing email issues.");
        var zone = TimeZoneInfo.FindSystemTimeZoneById(organization.GeoInfo.TimeZoneName);
        string from = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(start, DateTimeKind.Unspecified), zone).ToString("O");
        string to = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(start.AddMonths(1), DateTimeKind.Unspecified), zone).AddTicks(-1).ToString("O");
        Dictionary<string, AttributeValue> key = null;
        if (!string.IsNullOrWhiteSpace(cursor))
        {
            if (cursor.Length > 4096) throw new ArgumentException("Invalid issue cursor.");
            // DynamoDB sort keys are exact strings. Automatic JSON date parsing
            // changes fractional-second formatting and makes continuation invalid.
            using var reader = new Newtonsoft.Json.JsonTextReader(new System.IO.StringReader(
                System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(cursor))))
                { DateParseHandling = Newtonsoft.Json.DateParseHandling.None };
            var decoded = Newtonsoft.Json.Linq.JObject.Load(reader);
            if ((string)decoded["scope"] != scope || (string)decoded["month"] != month || (string)decoded["type"] != (eventType ?? ""))
                throw new ArgumentException("Issue cursor belongs to a different report.");
            key = new() { ["OrganizationKey"] = new(scope), ["EventID"] = new((string)decoded["id"]),
                ["EventTimestampUtc"] = new((string)decoded["time"]) };
        }
        var page = await client.QueryAsync(new QueryRequest
        {
            TableName = table, IndexName = "OrganizationDate", ScanIndexForward = false, Limit = 1000,
            KeyConditionExpression = "OrganizationKey = :scope AND EventTimestampUtc BETWEEN :from AND :to",
            ExpressionAttributeValues = new() { [":scope"] = new(scope), [":from"] = new(from), [":to"] = new(to) },
            ExclusiveStartKey = key
        });
        var issues = SelectIssues(page.Items.Where(r => Text(r, "OrganizationID") == organizationID && Text(r, "Runway") == environment), eventType)
            .Select(r => new {
                recipient = Text(r, "RecipientEmail"), event_type = Text(r, "EventType"),
                timestamp = TimeZoneInfo.ConvertTime(DateTimeOffset.Parse(Text(r, "EventTimestampUtc"), CultureInfo.InvariantCulture), zone).ToString("O"),
                contact_id = Text(r, "ContactID"), communication_id = Text(r, "CommunicationID"),
                ses_message_id = Text(r, "SESMessageID"), processing_status = Text(r, "ProcessingStatus"),
                reason = IssueReason(r), follow_up = IssueFollowUp(Text(r, "EventType"))
            }).ToArray();
        string next = "";
        if (page.LastEvaluatedKey?.Count > 0)
            next = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(Newtonsoft.Json.JsonConvert.SerializeObject(new {
                scope, month, type = eventType ?? "", id = Text(page.LastEvaluatedKey, "EventID"), time = Text(page.LastEvaluatedKey, "EventTimestampUtc")
            })));
        return new { issues, next_cursor = next, measurement_timezone = zone.Id };
    }

    public static async Task<object> ReadAsync(string organizationID, string month, ILambdaContext context,
        bool platform = false, string campaignID = "", string eventType = "", int issuePage = 0)
    {
        if (issuePage < 0 || issuePage > 499) throw new ArgumentException("Invalid issue page.");
        if (!DateTime.TryParseExact(month, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
            throw new ArgumentException("Email health requires a yyyy-MM measurement month.");
        string environment = EmailSendEligibilityService.EnvironmentName(AWSBaseClass.GetAlias(context));
        string table = Environment.GetEnvironmentVariable("EMAIL_DELIVERY_EVENT_TABLE");
        if (string.IsNullOrWhiteSpace(table)) throw new InvalidOperationException("Email event reporting is not configured.");
        if (!platform && string.IsNullOrWhiteSpace(organizationID)) throw new ArgumentException("Organization is required.");
        using var client = DbCRUD<EmailSuppressionListDb>.DBClient(context);
        var zone = TimeZoneInfo.Utc;
        if (!platform)
        {
            var organization = await DbCRUD<OrganizationDb>.ReadConsistentAsync(organizationID, context, client);
            string zoneName = organization?.GeoInfo?.TimeZoneName;
            if (string.IsNullOrWhiteSpace(zoneName))
                throw new InvalidOperationException("Configure the organization's time zone before viewing email health.");
            zone = TimeZoneInfo.FindSystemTimeZoneById(zoneName);
        }
        DateTime startUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(start, DateTimeKind.Unspecified), zone);
        DateTime endUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(start.AddMonths(1), DateTimeKind.Unspecified), zone);
        Dictionary<string, AttributeValue> cursor = null;
        var rows = new List<Dictionary<string, AttributeValue>>();
        do
        {
            var page = await client.QueryAsync(new QueryRequest
            {
                TableName = table, IndexName = platform ? "EnvironmentDate" : "OrganizationDate",
                KeyConditionExpression = "#scope = :scope AND EventTimestampUtc BETWEEN :start AND :end",
                ExpressionAttributeNames = new() { ["#scope"] = platform ? "Runway" : "OrganizationKey" },
                ExpressionAttributeValues = new()
                {
                    [":scope"] = new(platform ? environment : environment + "|" + organizationID),
                    [":start"] = new(startUtc.ToString("O")),
                    [":end"] = new(endUtc.AddTicks(-1).ToString("O"))
                }, ExclusiveStartKey = cursor, Limit = 1000
            });
            rows.AddRange(page.Items);
            if (rows.Count > 50000) throw new InvalidOperationException("Monthly reporting limit exceeded; use an analytics export. No partial totals returned.");
            cursor = page.LastEvaluatedKey;
        } while (cursor?.Count > 0);
        rows = rows.Where(r => (platform || Text(r,"OrganizationID") == organizationID) &&
            (string.IsNullOrEmpty(campaignID) || Text(r,"CampaignID") == campaignID)).ToList();
        var counts = Summarize(rows);
        return new
        {
            month, measurement_timezone = zone.Id, denominator = "accepted recipient Send events in the same calendar month in " + zone.Id,
            metric_description = "Application event-window rates; not the SES account reputation metric or a delivery-cohort rate.",
            counts, complaint_rate = Rate(counts,"Complaint"), bounce_rate = Rate(counts,"HardBounce"),
            severity = Severity(counts),
            suppressed_recipients_in_period = rows.Where(r => new[] { "Complaint", "HardBounce", "Unsubscribe" }.Contains(Text(r,"EventType")))
                .Select(r => Text(r,"RecipientEmail")).Where(email => email != "").Distinct().Count(),
            days = rows.GroupBy(r => TimeZoneInfo.ConvertTime(DateTimeOffset.Parse(Text(r,"EventTimestampUtc"),CultureInfo.InvariantCulture),zone).ToString("yyyy-MM-dd")).OrderBy(g => g.Key)
                .Select(g => new { day = g.Key, counts = Summarize(g) }),
            organizations = platform ? rows.GroupBy(r => Text(r,"OrganizationID"))
                .Select(g => new { organization_id = g.Key, counts = Summarize(g), severity = Severity(Summarize(g)) }).ToArray() : null,
            recent_issues = rows.Where(r => new[] { "Complaint", "HardBounce", "SoftBounce", "Reject", "Rendering Failure", "Subscription", "Unsubscribe" }.Contains(Text(r,"EventType")))
                .Where(r => string.IsNullOrEmpty(eventType) || Text(r,"EventType") == eventType)
                .OrderByDescending(r => Text(r,"EventTimestampUtc")).ThenBy(r => Text(r,"EventID")).Skip(issuePage * 100).Take(100).Select(r => new
                {
                    recipient = Mask(Text(r,"RecipientEmail")), event_type = Text(r,"EventType"),
                    timestamp = TimeZoneInfo.ConvertTime(DateTimeOffset.Parse(Text(r,"EventTimestampUtc"),CultureInfo.InvariantCulture),zone).ToString("O"), ses_message_id = Text(r,"SESMessageID"),
                    organization_id = Text(r,"OrganizationID"), campaign_id = Text(r,"CampaignID"),
                    processing_status = Text(r,"ProcessingStatus")
                })
        };
    }
    public static bool IsIssue(string type) => type is "Complaint" or "HardBounce" or "SoftBounce" or
        "PermanentBounce" or "UndeterminedBounce" or "Reject" or "Rendering Failure" or "Subscription" or "Unsubscribe";
    public static IEnumerable<Dictionary<string, AttributeValue>> SelectIssues(
        IEnumerable<Dictionary<string, AttributeValue>> rows, string eventType) =>
        rows.Where(r => r.GetValueOrDefault("IsTest")?.BOOL != true &&
            IsIssue(Text(r, "EventType")))
        .Where(r => string.IsNullOrWhiteSpace(eventType) || Text(r, "EventType") == eventType)
        .OrderByDescending(r => Text(r, "EventTimestampUtc")).ThenBy(r => Text(r, "EventID"));

    public static string IssueReason(Dictionary<string, AttributeValue> row) => Text(row, "EventType") switch
    {
        "Complaint" => "Reported as spam" + (Text(row, "ComplaintFeedbackType") == "" ? "" : " (" + Text(row, "ComplaintFeedbackType") + ")"),
        "HardBounce" => "Invalid or unavailable mailbox: " + Text(row, "BounceSubtype"),
        "SoftBounce" => "Temporary delivery failure: " + Text(row, "BounceSubtype"),
        _ => Text(row, "EventType")
    };

    public static string IssueFollowUp(string eventType) => eventType switch
    {
        "Complaint" => "Email blocked. Do not email to request confirmation or re-enable without reviewed consent.",
        "HardBounce" => "Address blocked. Verify a corrected address through an existing permitted alternative channel.",
        "SoftBounce" => "Temporary failure. Consent is unchanged; review repeated failures before retrying.",
        "Unsubscribe" or "Subscription" => "Review subscription preferences; do not automatically re-enroll.",
        _ => "Review the delivery issue before retrying."
    };

    private static string Text(Dictionary<string,AttributeValue> row,string key) => row.GetValueOrDefault(key)?.S ?? "";
    public static Dictionary<string,int> Summarize(IEnumerable<Dictionary<string,AttributeValue>> rows) =>
        rows.Where(r => r.GetValueOrDefault("IsTest")?.BOOL != true).GroupBy(r => string.Join("|",Text(r,"SESMessageID"),Text(r,"RecipientEmail"),Text(r,"EventType")))
            .Select(g => g.First()).GroupBy(r => Text(r,"EventType")).ToDictionary(g => g.Key,g => g.Count());
    private static double Rate(Dictionary<string,int> counts,string name) => counts.GetValueOrDefault("Send") == 0 ? 0 :
        (double)counts.GetValueOrDefault(name) / counts["Send"];
    public static string Severity(Dictionary<string,int> counts)
    {
        int minimum = int.TryParse(Environment.GetEnvironmentVariable("EMAIL_HEALTH_MINIMUM_SENDS"),out var value) && value > 0 ? value : 1000;
        if (counts.GetValueOrDefault("Send") < minimum) return "insufficient_sample";
        double rate = Rate(counts,"Complaint");
        return rate >= Threshold("EMAIL_COMPLAINT_ESCALATION",.005) ? "escalation" :
            rate >= Threshold("EMAIL_COMPLAINT_CRITICAL",.003) ? "critical" :
            rate >= Threshold("EMAIL_COMPLAINT_WARNING",.001) ? "warning" : "target";
    }
    private static double Threshold(string name,double fallback) =>
        double.TryParse(Environment.GetEnvironmentVariable(name),NumberStyles.Float,CultureInfo.InvariantCulture,out var value) && value > 0 && value <= 1 ? value : fallback;
    public static async Task<EmailReputationPolicy> ReadPolicyAsync(Amazon.DynamoDBv2.IAmazonDynamoDB client, string environment, string organization,
        System.Threading.CancellationToken cancellationToken = default)
    {
        foreach (string scope in string.IsNullOrWhiteSpace(organization) ? new[] { "platform" } : new[] { organization, "platform" })
        {
            var response = await client.GetItemAsync(new GetItemRequest
            {
                TableName = "EmailSuppressionList", ConsistentRead = true,
                Key = new() { ["Email"] = new(environment + "|policy|" + scope) }
            }, cancellationToken);
            string json = response.Item?.GetValueOrDefault("PolicyJson")?.S;
            if (string.IsNullOrWhiteSpace(json)) continue;
            var policy = Newtonsoft.Json.JsonConvert.DeserializeObject<EmailReputationPolicy>(json)
                ?? throw new InvalidOperationException("Email reputation policy is unavailable.");
            policy.Validate();
            return policy;
        }
        return EmailReputationPolicy.Defaults();
    }
    public static string Mask(string email)
    {
        int at=email.IndexOf('@');
        return at > 0 ? email[..1]+"***"+email[at..] : "Unavailable";
    }
}
