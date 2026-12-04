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
    public static async Task<object> ReadAsync(string organizationID, string month, ILambdaContext context,
        bool platform = false, string campaignID = "", string eventType = "")
    {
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
                .OrderByDescending(r => Text(r,"EventTimestampUtc")).Take(100).Select(r => new
                {
                    recipient = Mask(Text(r,"RecipientEmail")), event_type = Text(r,"EventType"),
                    timestamp = TimeZoneInfo.ConvertTime(DateTimeOffset.Parse(Text(r,"EventTimestampUtc"),CultureInfo.InvariantCulture),zone).ToString("O"), ses_message_id = Text(r,"SESMessageID"),
                    organization_id = Text(r,"OrganizationID"), campaign_id = Text(r,"CampaignID"),
                    processing_status = Text(r,"ProcessingStatus")
                })
        };
    }
    private static string Text(Dictionary<string,AttributeValue> row,string key) => row.GetValueOrDefault(key)?.S ?? "";
    public static Dictionary<string,int> Summarize(IEnumerable<Dictionary<string,AttributeValue>> rows) =>
        rows.GroupBy(r => string.Join("|",Text(r,"SESMessageID"),Text(r,"RecipientEmail"),Text(r,"EventType")))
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
    public static string Mask(string email)
    {
        int at=email.IndexOf('@');
        return at > 0 ? email[..1]+"***"+email[at..] : "Unavailable";
    }
}
