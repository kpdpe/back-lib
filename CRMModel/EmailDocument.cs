using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace ScanPay.CRM.Model;

/// <summary>Versioned content contract. Custom HTML passes the shared import sanitizer before rendering.</summary>
public sealed class EmailDocument
{
    public int SchemaVersion { get; set; } = 1;
    public string PreviewText { get; set; } = "";
    public List<EmailDocumentBlock> Blocks { get; set; } = new();
}

public sealed class EmailDocumentColumn
{
    public int Width { get; set; } = 50;
    public List<EmailDocumentBlock> Blocks { get; set; } = new();
}

public sealed class EmailDocumentAction
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    [JsonPropertyName("action_label")] public string ActionLabel { get; set; } = "";
    [JsonPropertyName("action_url")] public string ActionUrl { get; set; } = "";
    [JsonPropertyName("action_id")] public string ActionId { get; set; } = "";
    public bool Trackable { get; set; }
}

public sealed class EmailDocumentBlock
{
    public EmailDocumentAction CallToAction { get; set; }
    public string Id { get; set; } = "";
    public string Type { get; set; } = "text";
    public string Text { get; set; } = "";
    public string Url { get; set; } = "";
    public string Alt { get; set; } = "";
    public string Color { get; set; } = "#222222";
    public string Background { get; set; } = "#ffffff";
    public string Align { get; set; } = "left";
    public int Padding { get; set; } = 16;
    public int FontSize { get; set; } = 16;
    public string ResourceType { get; set; } = "";
    public string ResourceId { get; set; } = "";
    public bool ShowDate { get; set; } = true;
    public bool ShowLocation { get; set; } = true;
    public bool ShowGoal { get; set; } = true;
    public bool ShowRaised { get; set; } = true;
    public bool ShowPercentage { get; set; } = true;
    public string DestinationUrl { get; set; } = "";
    public int Width { get; set; } = 568;
    public int BorderRadius { get; set; } = 4;
    public string Font { get; set; } = "Arial";
    public int Weight { get; set; } = 400;
    public decimal LineHeight { get; set; } = 1.5m;
    public List<EmailDocumentColumn> Columns { get; set; } = new();
    [JsonIgnore] public EmailBlockResource Resource { get; set; }
}

public sealed class EmailBlockResource
{
    public string Title { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Url { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string DateLabel { get; set; } = "";
    public string Location { get; set; } = "";
    public string Currency { get; set; } = "";
    public decimal Goal { get; set; }
    public decimal Raised { get; set; }
}

public static class EmailDocumentRenderer
{
    public static readonly HashSet<string> ActionBlockTypes = new(StringComparer.Ordinal)
        { "button", "donation-cta", "sponsorship-cta", "event-registration", "raffle-promotion", "auction-promotion", "workshop-registration" };
    public static string ActionToken(int index) => "[EMAIL_ACTION_" + index.ToString(CultureInfo.InvariantCulture) + "]";
    public static bool HasActionTokens(string html) => html?.Contains("[EMAIL_ACTION_", StringComparison.Ordinal) == true;
    public static string PlaceActionHtml(string html, IReadOnlyList<string> actions)
    {
        for (int index = 0; index < actions.Count; index++)
            html = html.Replace(ActionToken(index), "<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\">" + actions[index] + "</table>", StringComparison.Ordinal);
        if (HasActionTokens(html)) throw new ArgumentException("A Call To Action is missing its saved properties.");
        return html;
    }
    public const int MaximumJsonBytes = 64000;
    private static readonly HashSet<string> Types = new(StringComparer.Ordinal)
        { "custom-html", "columns", "heading", "text", "image", "button", "divider", "spacer", "logo", "header", "footer",
          "social-links", "video", "impact-stats", "organization-mission", "contact-information", "donor-personalization" };
    public static readonly IReadOnlyDictionary<string, string> ResourceKinds = new Dictionary<string, string>
    {
        ["donation-cta"] = "campaign", ["campaign-progress"] = "campaign", ["campaign-summary"] = "campaign",
        ["campaign-image"] = "campaign", ["campaign-deadline"] = "campaign", ["event-image"] = "event", ["sponsorship-cta"] = "campaign", ["event-registration"] = "event",
        ["event-details"] = "event", ["raffle-promotion"] = "raffle", ["auction-promotion"] = "auction",
        ["workshop-registration"] = "class"
    };
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        MaxDepth = 12
    };

    public static EmailDocument Parse(string json, bool allowUnboundResources = false)
    {
        if (string.IsNullOrWhiteSpace(json) || Encoding.UTF8.GetByteCount(json) > MaximumJsonBytes)
            throw new ArgumentException("Email document must contain at most 64,000 UTF-8 bytes.");
        var document = JsonSerializer.Deserialize<EmailDocument>(json, Options)
            ?? throw new ArgumentException("Email document is required.");
        Validate(document, allowUnboundResources);
        return document;
    }

    public static string Serialize(EmailDocument document, bool allowUnboundResources = false)
    {
        Validate(document, allowUnboundResources);
        string json = JsonSerializer.Serialize(document, Options);
        if (Encoding.UTF8.GetByteCount(json) > MaximumJsonBytes)
            throw new ArgumentException("Email document is too large.");
        return json;
    }

    public static IEnumerable<EmailDocumentBlock> AllBlocks(EmailDocument document)
    {
        foreach (var block in document.Blocks)
        {
            if (block == null) throw new ArgumentException("A block is required.");
            yield return block;
            if (block.Columns == null) throw new ArgumentException("Columns cannot be null.");
            if (block.Type != "columns" && block.Columns.Count > 0) throw new ArgumentException("Only layout blocks can contain columns.");
            if (block.Type == "columns")
            {
                if (block.Columns.Count < 1 || block.Columns.Count > 4 || block.Columns.Any(c => c == null || c.Width < 10 || c.Width > 100 || c.Blocks == null) || block.Columns.Sum(c => c.Width) != 100)
                    throw new ArgumentException("Layouts require one to four columns with widths totaling 100%.");
                foreach (var child in block.Columns.SelectMany(c => c.Blocks))
                {
                    if (child == null || child.Type == "columns" || child.Columns == null || child.Columns.Count != 0)
                        throw new ArgumentException("Nested layouts are not supported.");
                    yield return child;
                }
            }
        }
    }

    public static void Validate(EmailDocument document, bool allowUnboundResources = false)
    {
        if (document == null || document.SchemaVersion != 1)
            throw new ArgumentException("Unsupported email document schema; original content was preserved.");
        if (document.PreviewText == null || document.PreviewText.Length > 250 || document.Blocks == null || document.Blocks.Count > 100)
            throw new ArgumentException("Email document exceeds supported limits.");
        EmailMergeFields.Validate(document.PreviewText);
        if (AllBlocks(document).Count(block => block.CallToAction != null) > 3)
            throw new ArgumentException("Emails support up to three calls to action.");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var block in AllBlocks(document))
        {
            if (ids.Count >= 100) throw new ArgumentException("Emails support at most 100 blocks including column content.");
            if (block == null || (!Types.Contains(block.Type ?? "") && !ResourceKinds.ContainsKey(block.Type ?? "")) || !Regex.IsMatch(block.Id ?? "", "^[a-zA-Z0-9_-]{1,64}$") || !ids.Add(block.Id))
                throw new ArgumentException("Blocks require a supported type and a unique ID.");
            if (ScanPay.DataModel.Model.EmailTrackingRenderer.IsTrackingUrl(block.Url) ||
                ScanPay.DataModel.Model.EmailTrackingRenderer.IsTrackingUrl(block.DestinationUrl) ||
                ScanPay.DataModel.Model.EmailTrackingRenderer.IsTrackingUrl(block.CallToAction?.ActionUrl))
                throw new ArgumentException("Reusable documents cannot contain recipient tracking URLs.");
            if (block.Text == null || block.Text.Length > (block.Type == "custom-html" ? 50000 : 10000) || block.Alt == null || block.Alt.Length > 500 || block.Url == null || block.Url.Length > 2048)
                throw new ArgumentException("Block content exceeds supported limits.");
            if (block.CallToAction is { } action)
            {
                if (!ActionBlockTypes.Contains(block.Type)) throw new ArgumentException("Call To Action settings require a button block.");
                if (string.IsNullOrWhiteSpace(action.Name) || action.Name.Length > 500 ||
                    string.IsNullOrWhiteSpace(action.Description) || action.Description.Length > 4000 ||
                    string.IsNullOrWhiteSpace(action.ActionLabel) || action.ActionLabel.Length > 500 ||
                    string.IsNullOrWhiteSpace(action.ActionUrl) || action.ActionUrl.Length > 2048 ||
                    action.ActionId == null || action.ActionId.Length > 128 || (action.Trackable && string.IsNullOrWhiteSpace(action.ActionId)))
                    throw new ArgumentException("Complete the name, tag line, button text and URL for each call to action.");
                if (!SafeActionUrl(action.ActionUrl)) throw new ArgumentException("Call To Action requires a safe destination URL or a classic destination token.");
            }
            EmailMergeFields.Validate(block.Text);
            if (block.Type == "custom-html") EmailImportSanitizer.Sanitize(block.Text);
            EmailMergeFields.Validate(block.Alt);
            if (!Regex.IsMatch(block.Color ?? "", "^#[0-9a-fA-F]{6}$") || !Regex.IsMatch(block.Background ?? "", "^#[0-9a-fA-F]{6}$") ||
                !new[] { "left", "center", "right" }.Contains(block.Align) || block.Padding < 0 || block.Padding > 64 || block.FontSize < 10 || block.FontSize > 48)
                throw new ArgumentException("Unsupported block styling.");
            if (!new[] { "Arial", "Helvetica", "Georgia", "Verdana", "Tahoma", "Times New Roman" }.Contains(block.Font) ||
                !new[] { 400, 600, 700 }.Contains(block.Weight) || block.LineHeight < 1 || block.LineHeight > 2.5m ||
                block.Width < 32 || block.Width > 600 || block.BorderRadius < 0 || block.BorderRadius > 32)
                throw new ArgumentException("Unsupported typography or dimensions.");
            if (block.CallToAction == null && ResourceKinds.TryGetValue(block.Type, out string kind) &&
                !(allowUnboundResources && string.IsNullOrEmpty(block.ResourceId) && block.ResourceType == kind) &&
                (block.ResourceType != kind || !Regex.IsMatch(block.ResourceId ?? "", "^[a-zA-Z0-9_-]{1,128}$")))
                throw new ArgumentException("Select a valid resource for this content block.");
            if (block.DestinationUrl == null || block.DestinationUrl.Length > 2048 || (block.DestinationUrl.Length > 0 && !SafeUrl(block.DestinationUrl)))
                throw new ArgumentException("Image destinations require an absolute HTTPS URL.");
            if (block.CallToAction == null && !string.IsNullOrEmpty(block.Url) && !SafeUrl(block.Url))
                throw new ArgumentException("Links and images require an absolute HTTPS URL without credentials.");
            if (new[] { "image", "logo", "video" }.Contains(block.Type) && (string.IsNullOrWhiteSpace(block.Url) || string.IsNullOrWhiteSpace(block.Alt)))
                throw new ArgumentException("Images require a hosted HTTPS URL and alternative text.");
            if (block.CallToAction == null && new[] { "button", "social-links" }.Contains(block.Type) && string.IsNullOrWhiteSpace(block.Url))
                throw new ArgumentException("Buttons require a destination URL.");
            if (block.Type == "video" && string.IsNullOrWhiteSpace(block.DestinationUrl))
                throw new ArgumentException("Video thumbnails require a destination URL.");
        }
    }

    public static bool SafeActionUrl(string value) =>
        value != null && !value.Any(char.IsControl) && !value.Contains('\\') &&
        (Regex.IsMatch(value, "^\\[[A-Z][A-Z0-9_]*\\]$") ||
         (Uri.TryCreate(Regex.Replace(value, @"\[[A-Z][A-Z0-9_]*\]", "token"), UriKind.Absolute, out var uri) && (uri.Scheme == "https" || uri.Scheme == "http") &&
          !string.IsNullOrWhiteSpace(uri.Host) && string.IsNullOrEmpty(uri.UserInfo)));

    public static bool SafeUrl(string value) =>
        value != null && !value.Contains("{{") && !value.Contains("}}") && !value.Any(char.IsControl) && !value.Contains('\\') &&
        Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps &&
        !string.IsNullOrWhiteSpace(uri.Host) && string.IsNullOrEmpty(uri.UserInfo);

    private static string Escape(string value) => WebUtility.HtmlEncode(value);

    /// <summary>Body fragment only; the existing delivery wrapper owns sender identity/unsubscribe.</summary>
    private static EmailDocument BoundContent(EmailDocument document)
    {
        var copy = Parse(Serialize(document, true), true);
        void RemoveEmpty(List<EmailDocumentBlock> blocks)
        {
            blocks.RemoveAll(block => block.CallToAction == null && ResourceKinds.ContainsKey(block.Type) && string.IsNullOrEmpty(block.ResourceId));
            foreach (var block in blocks)
                foreach (var column in block.Columns) RemoveEmpty(column.Blocks);
        }
        RemoveEmpty(copy.Blocks);
        // Preserve resolved data for bound resources; JSON intentionally excludes that trusted data.
        var resources = AllBlocks(document).ToDictionary(block => block.Id, block => block.Resource);
        foreach (var block in AllBlocks(copy)) block.Resource = resources[block.Id];
        return copy;
    }

    public static string Render(EmailDocument document, EmailMergeContext merge = null, bool allowUnboundResources = false)
    {
        Validate(document, allowUnboundResources);
        if (allowUnboundResources) document = BoundContent(document);
        var actionIndexes = AllBlocks(document).Where(block => block.CallToAction != null)
            .Select((block, index) => new { block.Id, Index = index }).ToDictionary(item => item.Id, item => item.Index);
        return RenderCore(document, merge, false, actionIndexes);
    }

    private static string RenderCore(EmailDocument document, EmailMergeContext merge, bool nested, IReadOnlyDictionary<string, int> actionIndexes)
    {
        var output = new StringBuilder();
        if (!nested && document.Blocks.Any(b => b.Type == "columns"))
            output.Append("<style>@media screen and (max-width:600px){.ga-email-column{display:block!important;width:100%!important;max-width:100%!important}}</style>");
        output.Append("<div style=\"display:none;max-height:0;overflow:hidden;mso-hide:all\">")
            .Append(Escape(EmailMergeFields.Resolve(document.PreviewText, merge))).Append("</div>");
        output.Append("<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"width:100%;max-width:600px;margin:0 auto;border-collapse:collapse\">");
        foreach (var block in document.Blocks)
        {
            output.Append($"<tr><td align=\"{block.Align}\" bgcolor=\"{block.Background}\" style=\"padding:{block.Padding}px;color:{block.Color};background-color:{block.Background};font-family:{block.Font},Arial,sans-serif;font-size:{block.FontSize}px;font-weight:{block.Weight};line-height:{block.LineHeight.ToString(CultureInfo.InvariantCulture)};text-align:{block.Align}\">");
            string text = Escape(EmailMergeFields.Resolve(block.Text, merge)).Replace("\r\n", "\n").Replace("\n", "<br>");
            if (block.CallToAction != null)
            {
                output.Append(ActionToken(actionIndexes[block.Id])).Append("</td></tr>");
                continue;
            }
            switch (block.Type)
            {
                case "custom-html":
                    string imported = EmailImportSanitizer.RenderFragment(block.Text, merge);
                    output.Append(imported);
                    break;
                case "columns":
                    output.Append("<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\"><tr>");
                    foreach (var column in block.Columns)
                    {
                        output.Append($"<td class=\"ga-email-column\" width=\"{column.Width}%\" valign=\"top\" style=\"width:{column.Width}%;vertical-align:top\">");
                        output.Append(RenderCore(new EmailDocument { Blocks = column.Blocks }, merge, true, actionIndexes)).Append("</td>");
                    }
                    output.Append("</tr></table>");
                    break;
                case "heading": case "header": output.Append($"<h2 style=\"margin:0;font-size:{block.FontSize}px;line-height:1.3\">{text}</h2>"); break;
                case "text": case "footer": case "impact-stats": case "organization-mission": case "contact-information": case "donor-personalization": output.Append(text); break;
                case "image": case "logo": case "video": output.Append(Image(block, block.Url, EmailMergeFields.Resolve(block.Alt, merge))); break;
                case "button": case "social-links": output.Append(Button(block, block.Url, EmailMergeFields.Resolve(block.Text, merge))); break;
                case "divider": output.Append($"<table role=\"presentation\" width=\"100%\"><tr><td style=\"border-top:1px solid {block.Color};font-size:1px\">&#8203;</td></tr></table>"); break;
                case "spacer": output.Append("<div style=\"height:16px;line-height:16px\">&#160;</div>"); break;
                default: output.Append(RenderResource(block, merge)); break;
            }
            output.Append("</td></tr>");
        }
        output.Append("</table>");
        if (Encoding.UTF8.GetByteCount(output.ToString()) > 128000)
            throw new ArgumentException("Rendered email exceeds the supported size.");
        return output.ToString();
    }

    private static string Button(EmailDocumentBlock block, string url, string label)
    {
        if (!SafeUrl(url)) throw new ArgumentException("Resource URL is not a safe HTTPS destination.");
        return $"<table role=\"presentation\" align=\"{block.Align}\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\"><tr><td bgcolor=\"{block.Color}\" style=\"padding:12px 24px;border-radius:{block.BorderRadius}px\"><a href=\"{Escape(url)}\" style=\"color:{block.Background};font-family:Arial,Helvetica,sans-serif;text-decoration:none;font-weight:bold\">{Escape(label)}</a></td></tr></table>";
    }

    private static string Image(EmailDocumentBlock block, string url, string alt)
    {
        if (!SafeUrl(url)) throw new ArgumentException("Image requires a hosted HTTPS URL.");
        string image = $"<img src=\"{Escape(url)}\" alt=\"{Escape(alt)}\" width=\"{block.Width}\" style=\"display:block;width:100%;max-width:{block.Width}px;height:auto;border:0\">";
        return string.IsNullOrEmpty(block.DestinationUrl) ? image : $"<a href=\"{Escape(block.DestinationUrl)}\">{image}</a>";
    }

    private static string RenderResource(EmailDocumentBlock block, EmailMergeContext merge)
    {
        var resource = block.Resource ?? throw new ArgumentException("Resource blocks must be authorized and resolved before rendering.");
        if (block.Type is "campaign-image" or "event-image") return Image(block, resource.ImageUrl, string.IsNullOrWhiteSpace(block.Alt) ? resource.Title : block.Alt);
        if (block.Type == "campaign-deadline") return string.IsNullOrWhiteSpace(resource.DateLabel) ? "" : $"<strong>Campaign closing date</strong><p>{Escape(resource.DateLabel)}</p>";
        if (block.Type == "campaign-summary") return $"<strong>{Escape(resource.Title)}</strong><p>{Escape(resource.Summary)}</p>";
        if (block.Type == "event-details") return $"<strong>{Escape(resource.Title)}</strong>" +
            (block.ShowDate ? $"<p>{Escape(resource.DateLabel)}</p>" : "") + (block.ShowLocation ? $"<p>{Escape(resource.Location)}</p>" : "");
        if (block.Type == "campaign-progress")
        {
            decimal percentage = resource.Goal > 0 ? Math.Clamp(resource.Raised / resource.Goal * 100, 0, 100) : 0;
            string display = (block.ShowRaised ? $"{resource.Currency} {resource.Raised.ToString("N2", CultureInfo.InvariantCulture)} raised. " : "") +
                (block.ShowGoal ? $"Goal: {resource.Currency} {resource.Goal.ToString("N2", CultureInfo.InvariantCulture)}. " : "") +
                (block.ShowPercentage && resource.Goal > 0 ? $"{percentage:0}% of goal." : "");
            return $"<strong>{Escape(resource.Title)}</strong><p>{Escape(display)}</p><table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\"><tr><td width=\"{percentage.ToString("0", CultureInfo.InvariantCulture)}%\" bgcolor=\"{block.Color}\" height=\"12\"></td><td bgcolor=\"#eeeeee\" height=\"12\"></td></tr></table>";
        }
        string details = block.Type == "event-registration" ? $"<strong>{Escape(resource.Title)}</strong>" +
            (block.ShowDate ? $"<p>{Escape(resource.DateLabel)}</p>" : "") + (block.ShowLocation ? $"<p>{Escape(resource.Location)}</p>" : "") : "";
        return details + Button(block, resource.Url, EmailMergeFields.Resolve(block.Text, merge));
    }

    private static string ResourcePlainText(EmailDocumentBlock block, EmailMergeContext merge)
    {
        var resource = block.Resource ?? throw new ArgumentException("Resource blocks must be authorized and resolved before rendering.");
        if (block.Type == "campaign-deadline") return resource.DateLabel;
        if (block.Type == "campaign-summary") return resource.Title + "\n" + resource.Summary;
        if (block.Type is "campaign-image" or "event-image") return string.IsNullOrWhiteSpace(block.Alt) ? resource.Title : EmailMergeFields.Resolve(block.Alt, merge);
        if (block.Type == "campaign-progress")
        {
            var percentage = resource.Goal > 0 ? Math.Clamp(resource.Raised / resource.Goal * 100, 0, 100) : 0;
            return resource.Title + "\n" +
                (block.ShowRaised ? resource.Currency + " " + resource.Raised.ToString("N2", CultureInfo.InvariantCulture) + " raised. " : "") +
                (block.ShowGoal ? "Goal: " + resource.Currency + " " + resource.Goal.ToString("N2", CultureInfo.InvariantCulture) + ". " : "") +
                (block.ShowPercentage && resource.Goal > 0 ? percentage.ToString("0", CultureInfo.InvariantCulture) + "% of goal." : "");
        }
        var details = resource.Title;
        if (block.Type is "event-registration" or "event-details")
        {
            if (block.ShowDate && !string.IsNullOrWhiteSpace(resource.DateLabel)) details += "\n" + resource.DateLabel;
            if (block.ShowLocation && !string.IsNullOrWhiteSpace(resource.Location)) details += "\n" + resource.Location;
            if (block.Type == "event-details") return details;
        }
        return details + "\n" + EmailMergeFields.Resolve(block.Text, merge) + " (" + resource.Url + ")";
    }

    public static string PlainText(EmailDocument document, EmailMergeContext merge = null, bool allowUnboundResources = false)
    {
        Validate(document, allowUnboundResources);
        if (allowUnboundResources) document = BoundContent(document);
        return string.Join("\n\n", AllBlocks(document).Select(block => block.CallToAction is { } action
            ? action.Name + "\n" + action.Description + "\n" + action.ActionLabel + " (" + action.ActionUrl + ")"
            : block.Type switch
        {
            "image" or "logo" or "video" => EmailMergeFields.Resolve(block.Alt, merge) + (block.DestinationUrl.Length > 0 ? " (" + block.DestinationUrl + ")" : ""),
            "button" or "social-links" => EmailMergeFields.Resolve(block.Text, merge) + " (" + block.Url + ")",
            "custom-html" => ScanPay.DataModel.Model.EmailTrackingRenderer.PlainText(EmailImportSanitizer.RenderFragment(block.Text, merge)),
            "divider" or "spacer" or "columns" => "",
            _ => ResourceKinds.ContainsKey(block.Type) ? ResourcePlainText(block, merge) : EmailMergeFields.Resolve(block.Text, merge)
        }).Where(value => value.Length > 0));
    }
}
