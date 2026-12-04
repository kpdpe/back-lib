using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ScanPay.CRM.Model;

/// <summary>Explicit authorized inputs only. No reflection, expression evaluation or recursive expansion.</summary>
public sealed class EmailMergeContext
{
    public string FirstName { get; init; }
    public string LastName { get; init; }
    public string OrganizationName { get; init; }
    public string CampaignName { get; init; }
    public decimal? CampaignGoal { get; init; }
    public string EventName { get; init; }
    public DateTimeOffset? EventDate { get; init; }
    public decimal? DonorTotalGiven { get; init; }
    public string CurrencyCode { get; init; }
    public string OrganizationTimeZone { get; init; }
}

public static class EmailMergeFields
{
    private static readonly Regex Tokens = new(@"\{\{(?<expression>.*?)\}\}", RegexOptions.Singleline, TimeSpan.FromSeconds(1));
    private static readonly Regex Expression = new("^\\s*(?<field>[a-z_]+\\.[a-z_]+)\\s*(?:\\|\\s*default:\\s*\"(?<fallback>[^\"{}\\r\\n]{0,100})\"\\s*)?$", RegexOptions.None, TimeSpan.FromSeconds(1));
    public static readonly IReadOnlyDictionary<string, Func<EmailMergeContext, string>> Registry =
        new Dictionary<string, Func<EmailMergeContext, string>>(StringComparer.Ordinal)
        {
            ["contact.first_name"] = c => c.FirstName,
            ["contact.last_name"] = c => c.LastName,
            ["organization.name"] = c => c.OrganizationName,
            ["campaign.name"] = c => c.CampaignName,
            ["campaign.goal"] = c => Money(c.CampaignGoal, c.CurrencyCode),
            ["event.name"] = c => c.EventName,
            ["event.date"] = c => Date(c.EventDate, c.OrganizationTimeZone),
            ["donor.total_given"] = c => Money(c.DonorTotalGiven, c.CurrencyCode)
        };

    public static void Validate(string text)
    {
        text ??= "";
        string remaining = Tokens.Replace(text, match => { Parse(match.Groups["expression"].Value); return ""; });
        if (remaining.Contains("{{") || remaining.Contains("}}")) throw new ArgumentException("Incomplete merge field.");
    }

    public static string Resolve(string text, EmailMergeContext context)
    {
        Validate(text);
        if (context == null) return text ?? ""; // Save preserves expressions; preview/send supply an authorized context.
        return Tokens.Replace(text ?? "", match =>
        {
            var expression = Parse(match.Groups["expression"].Value);
            string value = Registry[expression.Groups["field"].Value](context);
            if (string.IsNullOrWhiteSpace(value)) value = expression.Groups["fallback"].Success
                ? expression.Groups["fallback"].Value : expression.Groups["field"].Value == "contact.first_name" ? "Friend" : "";
            if (value.Length > 2000) throw new ArgumentException("Merge field exceeds the supported length.");
            return value;
        });
    }

    private static Match Parse(string expression)
    {
        var match = Expression.Match(expression);
        if (!match.Success || !Registry.ContainsKey(match.Groups["field"].Value))
            throw new ArgumentException("Unsupported merge field or formatting expression.");
        return match;
    }

    private static string Money(decimal? value, string currency) => !value.HasValue || !Regex.IsMatch(currency ?? "", "^[A-Z]{3}$")
        ? null : currency + " " + value.Value.ToString("N2", CultureInfo.InvariantCulture);

    private static string Date(DateTimeOffset? value, string zone)
    {
        if (!value.HasValue || string.IsNullOrWhiteSpace(zone)) return null;
        try { return TimeZoneInfo.ConvertTime(value.Value, TimeZoneInfo.FindSystemTimeZoneById(zone)).ToString("MMM d, yyyy h:mm tt", CultureInfo.InvariantCulture) + " (" + zone + ")"; }
        catch (TimeZoneNotFoundException) { return null; }
        catch (InvalidTimeZoneException) { return null; }
    }
}
