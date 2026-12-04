using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace ScanPay.DataModel.Model;

/// <summary>Final HTML enforcement using the existing pixel endpoint and delivery identifier.</summary>
public static class EmailTrackingRenderer
{
    public const string PixelPath = "/organization/tracking/email/pixel";
    private static readonly string[] Hosts = { "6op50ujgu6.execute-api.us-east-1.amazonaws.com", "api.gogiveanywhere.com" };

    public static bool IsTrackingUrl(string value)
    {
        return Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
            Hosts.Contains(uri.Host, StringComparer.OrdinalIgnoreCase) &&
            uri.AbsolutePath.EndsWith(PixelPath, StringComparison.OrdinalIgnoreCase);
    }

    public static string PixelUrl(CRMEmailDeliveryDb delivery, string environment)
    {
        if (delivery == null || string.IsNullOrWhiteSpace(delivery.OrganizationID) ||
            !Regex.IsMatch(delivery.EmailDeliveryID ?? "", @"^[A-Za-z0-9_-]{16,128}$", RegexOptions.None, TimeSpan.FromSeconds(1)))
            throw new InvalidOperationException("Valid internal delivery tracking context is required.");
        string runway = EmailSendEligibilityService.EnvironmentName(environment);
        if (EmailSendEligibilityService.EnvironmentName(delivery.Runway) != runway)
            throw new InvalidOperationException("Tracking context belongs to another environment.");
        return "https://6op50ujgu6.execute-api.us-east-1.amazonaws.com/" + runway + PixelPath +
            "?email_tracking_id=" + Uri.EscapeDataString(delivery.EmailDeliveryID);
    }

    public static string EnsureTrackingPixel(string html, CRMEmailDeliveryDb delivery, string environment, bool engagementEnabled)
    {
        if (string.IsNullOrWhiteSpace(html))
            throw new InvalidOperationException("An HTML email requires content.");
        var document = new HtmlParser().ParseDocument(html);
        if (HasHiddenTracking(document))
            throw new InvalidOperationException("Tracking pixels cannot appear inside conditional email markup.");
        // DOM attributes handle casing, whitespace, quoting, encoded query delimiters and old unmarked pixels.
        foreach (var image in document.QuerySelectorAll("img").Where(IsTrackingImage).ToArray()) image.Remove();
        bool eligible = engagementEnabled && delivery != null && !delivery.IsTest && !delivery.OpenTrackingRestricted;
        string expected = null;
        if (eligible)
        {
            expected = PixelUrl(delivery, environment);
            var pixel = document.CreateElement("img");
            pixel.SetAttribute("data-ga-open-tracking", "true");
            pixel.SetAttribute("src", expected);
            pixel.SetAttribute("width", "1");
            pixel.SetAttribute("height", "1");
            pixel.SetAttribute("alt", "");
            pixel.SetAttribute("style", "display:block;width:1px;height:1px;border:0;");
            document.Body.AppendChild(pixel);
        }
        string result = string.Concat(document.ChildNodes.Select(node => node is IElement element ? element.OuterHtml :
            node.NodeType == NodeType.Comment ? "<!--" + node.TextContent + "-->" :
            node.NodeType == NodeType.DocumentType ? "<!DOCTYPE html>" : ""));
        ValidateFinalHtml(result, expected);
        return result;
    }

    private static bool IsTrackingImage(IElement element) =>
        element.HasAttribute("data-ga-open-tracking") || IsTrackingUrl(element.GetAttribute("src"));

    public static void RequireReusableContent(string html)
    {
        var document = new HtmlParser().ParseDocument(html);
        if (document.QuerySelectorAll("[src],[href],[data-ga-open-tracking]").Any(element =>
            element.HasAttribute("data-ga-open-tracking") || IsTrackingUrl(element.GetAttribute("src")) ||
            IsTrackingUrl(element.GetAttribute("href"))) || HasHiddenTracking(document))
            throw new ArgumentException("Reusable templates cannot contain recipient tracking pixels or URLs.");
    }

    public static void ValidateFinalHtml(string html, string expectedUrl)
    {
        var parsed = new HtmlParser().ParseDocument(html);
        var pixels = parsed.QuerySelectorAll("img").Where(IsTrackingImage).ToArray();
        if (pixels.Length != (expectedUrl == null ? 0 : 1) ||
            (expectedUrl != null && (pixels[0].GetAttribute("src") != expectedUrl ||
                pixels[0].GetAttribute("width") != "1" || pixels[0].GetAttribute("height") != "1")))
            throw new InvalidOperationException("Final email tracking validation failed.");
        // Conditional comments can contain Outlook-only images outside the normal DOM.
        // Reject those hidden tracking copies instead of silently delivering two pixels.
        if (HasHiddenTracking(parsed))
            throw new InvalidOperationException("Tracking pixels cannot appear inside conditional email markup.");
    }

    private static bool HasHiddenTracking(INode node)
    {
        if (node.NodeType == NodeType.Comment &&
            (node.TextContent.Contains(PixelPath, StringComparison.OrdinalIgnoreCase) ||
             node.TextContent.Contains("data-ga-open-tracking", StringComparison.OrdinalIgnoreCase))) return true;
        return node.ChildNodes.Any(HasHiddenTracking);
    }

    public static string PlainText(string html)
    {
        var document = new HtmlParser().ParseDocument(html ?? "");
        foreach (var element in document.QuerySelectorAll("script,style,img")) element.Remove();
        foreach (var link in document.QuerySelectorAll("a[href]"))
            link.TextContent += " (" + link.GetAttribute("href") + ")";
        foreach (var block in document.QuerySelectorAll("p,div,tr,h1,h2,h3,li,br"))
            block.AppendChild(document.CreateTextNode("\n"));
        return document.Body.TextContent.Trim();
    }
}
