using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ScanPay.Artifact.Model;

public sealed record SanitizedHtmlArtifact(string Html, IReadOnlyList<string> Warnings);

/// <summary>Allowlisted email markup. Parsing does not enable browsing, scripting or resource loading.</summary>
public static class HtmlArtifactSanitizer
{
    private static readonly HashSet<string> Elements = new(
        "html head body title style table thead tbody tfoot tr td th caption colgroup col div p span h1 h2 h3 h4 h5 h6 a img br hr b strong i em u s small sub sup ul ol li blockquote center font pre code".Split(' '));
    private static readonly HashSet<string> Attributes = new(
        "id class title lang dir role aria-label align valign width height bgcolor border cellpadding cellspacing colspan rowspan alt style color face size".Split(' '));
    private static readonly HashSet<string> Properties = new(
        ("color background-color font font-family font-size font-weight font-style line-height letter-spacing text-align text-decoration text-transform " +
         "vertical-align white-space word-break overflow-wrap width min-width max-width height min-height max-height margin margin-top margin-right margin-bottom margin-left " +
         "padding padding-top padding-right padding-bottom padding-left border border-top border-right border-bottom border-left border-width border-style border-color border-radius " +
         "border-collapse border-spacing display table-layout list-style-type mso-line-height-rule mso-table-lspace mso-table-rspace").Split(' '));
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(200);

    public static SanitizedHtmlArtifact Sanitize(string html, Uri baseUri = null)
    {
        if (string.IsNullOrWhiteSpace(html) || Encoding.UTF8.GetByteCount(html) > 2 * 1024 * 1024)
            throw new ArgumentException("Provide HTML of at most 2 MB.");
        var warnings = new HashSet<string>(StringComparer.Ordinal);
        var document = new HtmlParser().ParseDocument(html);
        if (document.All.Length > 20000) throw new ArgumentException("The HTML contains too many elements.");
        RemoveComments(document, warnings, 0);
        foreach (var element in document.All.ToArray())
        {
            if (element.HasAttribute("data-ga-open-tracking"))
            {
                element.Remove();
                warnings.Add("Tracking images were removed from reusable content and previews.");
                continue;
            }
            if (!Elements.Contains(element.LocalName) || element.NamespaceUri != "http://www.w3.org/1999/xhtml")
            {
                warnings.Add("Unsafe or unsupported elements were removed. Review the preview before continuing.");
                element.Remove();
                continue;
            }
            if (element.LocalName == "style") element.TextContent = Stylesheet(element.TextContent, warnings);
            foreach (var attribute in element.Attributes.ToArray())
            {
                string name = attribute.LocalName;
                if (attribute.NamespaceUri != null || (!Attributes.Contains(name) &&
                    !(element.LocalName == "a" && name == "href") && !(element.LocalName == "img" && name == "src")))
                {
                    element.RemoveAttribute(attribute.Name);
                    warnings.Add("Unsupported HTML attributes were removed.");
                }
                else if (name == "style") element.SetAttribute(name, Declarations(attribute.Value, warnings));
                else if (name is "href" or "src")
                {
                    string value = SafeUrl(attribute.Value, name == "src", baseUri);
                    if (value == null)
                    {
                        element.RemoveAttribute(name);
                        warnings.Add("Some images or links could not be imported. Use public HTTPS URLs.");
                    }
                    else element.SetAttribute(name, value);
                }
            }
            if (element.LocalName == "img" &&
                ((element.GetAttribute("src") ?? "").Contains("/organization/tracking/email/pixel", StringComparison.OrdinalIgnoreCase) ||
                 element.GetAttribute("width") == "1" && element.GetAttribute("height") == "1"))
            {
                element.Remove();
                warnings.Add("Tracking images were removed from reusable content and previews.");
            }
        }
        if (string.IsNullOrWhiteSpace(document.Body.TextContent) && document.QuerySelector("img[src],hr") == null)
            throw new ArgumentException("The import contains no supported email content.");
        return new SanitizedHtmlArtifact("<!doctype html>" + document.DocumentElement.OuterHtml, warnings.ToArray());
    }

    private static void RemoveComments(INode node, HashSet<string> warnings, int depth)
    {
        if (depth > 128) throw new ArgumentException("The HTML nesting exceeds the supported limit.");
        foreach (var child in node.ChildNodes.ToArray())
        {
            if (child.NodeType == NodeType.Comment)
            {
                if (child.TextContent.Contains("[if", StringComparison.OrdinalIgnoreCase))
                    warnings.Add("Outlook conditional markup was removed; check Outlook layout before sending.");
                node.RemoveChild(child);
            }
            else RemoveComments(child, warnings, depth + 1);
        }
    }

    public static string SafeUrl(string value, bool image, Uri baseUri = null)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Any(char.IsControl) || value.Contains('\\')) return null;
        value = value.Trim();
        if (Regex.IsMatch(value, "^\\[[A-Z][A-Z0-9_]*\\]$", RegexOptions.None, RegexTimeout)) return value;
        if (!image && value.StartsWith('#')) return value;
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
        {
            if (baseUri == null || !Uri.TryCreate(baseUri, value, out uri)) return null;
        }
        if (!image && uri.Scheme is "mailto" or "tel") return uri.AbsoluteUri;
        if (uri.Scheme != "https" || uri.UserInfo.Length != 0) return null;
        try { ArtifactUrlPolicy.ValidateRemoteUri(uri.AbsoluteUri); }
        catch (ArgumentException) { return null; }
        return Uri.IsWellFormedUriString(value, UriKind.Absolute) ? value : uri.AbsoluteUri;
    }

    public static string Declarations(string css, HashSet<string> warnings)
    {
        var output = new List<string>();
        foreach (string declaration in css.Split(';'))
        {
            if (string.IsNullOrWhiteSpace(declaration)) continue;
            int colon = declaration.IndexOf(':');
            string property = colon > 0 ? declaration[..colon].Trim().ToLowerInvariant() : "";
            string value = colon > 0 ? declaration[(colon + 1)..].Trim() : "";
            // No escapes, comments, URL functions, variables, expressions or imported resources.
            // A narrow value alphabet preserves common email CSS without interpreting arbitrary CSS.
            if (!Properties.Contains(property) || value.Length == 0 || value.Length > 300 ||
                !Regex.IsMatch(value, "^[a-zA-Z0-9 #%,.()!'+/\\-]+$", RegexOptions.None, RegexTimeout) ||
                Regex.IsMatch(value, @"(?:url|expression|var|attr|image|paint|element)\s*\(|/\*|\*/", RegexOptions.IgnoreCase, RegexTimeout) ||
                Regex.Matches(value, @"[a-zA-Z-]+\s*\(", RegexOptions.None, RegexTimeout).Any(match =>
                    !Regex.IsMatch(match.Value, @"^(rgb|rgba|hsl|hsla)\s*\($", RegexOptions.IgnoreCase, RegexTimeout)))
            {
                warnings.Add("Unsupported CSS was removed; review layout differences, especially in Outlook.");
                continue;
            }
            output.Add(property + ":" + value);
        }
        return string.Join(';', output);
    }

    public static string Stylesheet(string css, HashSet<string> warnings, int depth = 0)
    {
        if (depth > 2 || css.Length > 128000)
        {
            warnings.Add("An oversized or deeply nested stylesheet was removed.");
            return "";
        }
        var result = new StringBuilder();
        int cursor = 0;
        while (cursor < css.Length)
        {
            int opening = css.IndexOf('{', cursor);
            if (opening < 0) break;
            string selector = css[cursor..opening].Trim();
            int level = 1, end = opening + 1;
            while (end < css.Length && level > 0)
            {
                if (css[end] == '{') level++;
                if (css[end] == '}') level--;
                end++;
            }
            if (level != 0) { warnings.Add("Malformed CSS was removed."); break; }
            string body = css[(opening + 1)..(end - 1)];
            bool media = Regex.IsMatch(selector, @"^@media\s+(?:only\s+)?(?:screen|all)?[a-zA-Z0-9\s():.\-]+$", RegexOptions.None, RegexTimeout);
            bool ordinary = Regex.IsMatch(selector, @"^[a-zA-Z0-9\s.#,:>+*_-]+$", RegexOptions.None, RegexTimeout);
            if (media || ordinary)
                result.Append(selector).Append('{').Append(media ? Stylesheet(body, warnings, depth + 1) : Declarations(body, warnings)).Append('}');
            else warnings.Add("Unsupported CSS rules were removed.");
            cursor = end;
        }
        if (cursor < css.Length && !string.IsNullOrWhiteSpace(css[cursor..])) warnings.Add("Unsupported CSS rules were removed.");
        return result.ToString();
    }

}
