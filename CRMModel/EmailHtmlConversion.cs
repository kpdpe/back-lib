using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ScanPay.CRM.Model;

public sealed record EmailHtmlConversionResult(EmailDocument Document, string Html,
    int ConvertedBlocks, int PreservedHtmlBlocks, IReadOnlyList<string> Warnings);

/// <summary>Conservative conversion into the existing schema. Complex layout stays in safe HTML blocks.</summary>
public static class EmailHtmlConversion
{
    public static EmailHtmlConversionResult Convert(string html)
    {
        var sanitized = EmailImportSanitizer.Sanitize(html);
        var parsed = new HtmlParser().ParseDocument(sanitized.Html);
        var warnings = sanitized.Warnings.ToList();
        var document = new EmailDocument();
        int converted = 0, preserved = 0;
        // Document CSS can affect arbitrary descendants. Preserve the entire fragment rather than
        // claim lossless conversion after discarding selectors, media queries or table relationships.
        if (parsed.QuerySelector("style") != null)
        {
            document.Blocks.Add(Preserve(parsed.Head.InnerHtml + parsed.Body.InnerHtml));
            preserved++;
            warnings.Add("Document styles were preserved in a custom HTML block. Edit that block's source to retain its layout.");
        }
        else
        {
            foreach (var node in parsed.Body.ChildNodes)
            {
                if (node is not IElement element)
                {
                    if (!string.IsNullOrWhiteSpace(node.TextContent))
                    {
                        document.Blocks.Add(new EmailDocumentBlock { Id = Guid.NewGuid().ToString("N"), Type = "text", Text = node.TextContent });
                        converted++;
                    }
                    continue;
                }
                var block = Native(element);
                if (block == null)
                {
                    document.Blocks.Add(Preserve(element.OuterHtml));
                    preserved++;
                }
                else { document.Blocks.Add(block); converted++; }
            }
        }
        preserved = EmailDocumentRenderer.AllBlocks(document).Count(block => block.Type == "custom-html");
        converted = EmailDocumentRenderer.AllBlocks(document).Count(block => block.Type != "custom-html");
        if (preserved > 0) warnings.Add("Complex or styled sections remain custom HTML; their contents are not individual visual blocks.");
        warnings.Add("Conversion can change spacing and typography. Review and explicitly accept the converted preview.");
        EmailDocumentRenderer.Validate(document);
        return new EmailHtmlConversionResult(document, EmailDocumentRenderer.Render(document), converted, preserved, warnings);
    }

    private static EmailDocumentBlock Preserve(string html) => new()
    {
        Id = Guid.NewGuid().ToString("N"), Type = "custom-html", Text = html, Padding = 0
    };

    private static EmailDocumentBlock Native(IElement element)
    {
        // Preserve inline styles and mixed markup instead of silently losing formatting or tokens.
        if (element.HasAttribute("class")) return null;
        if (element.LocalName == "br" || element.LocalName == "div" && element.Children.Length == 0 &&
            string.IsNullOrWhiteSpace(element.TextContent) &&
            System.Text.RegularExpressions.Regex.IsMatch(element.GetAttribute("style") ?? "", @"^\s*height\s*:\s*16px\s*;?\s*$"))
            return new EmailDocumentBlock { Id = Guid.NewGuid().ToString("N"), Type = "spacer", Padding = 0 };
        if (element.LocalName == "table" && !element.HasAttribute("style"))
        {
            var rows = element.QuerySelectorAll("tr");
            if (rows.Length != 1 || element.QuerySelectorAll("table").Length != 0) return null;
            var cells = rows[0].Children;
            if (cells.Length is < 1 or > 4 || cells.Any(cell => cell.LocalName is not ("td" or "th") || cell.Attributes.Length != 0)) return null;
            var layout = new EmailDocumentBlock { Id = Guid.NewGuid().ToString("N"), Type = "columns", Padding = 0 };
            foreach (var cell in cells)
            {
                var column = new EmailDocumentColumn { Width = 100 / cells.Length + (layout.Columns.Count == 0 ? 100 % cells.Length : 0) };
                if (cell.Children.Length == 0) column.Blocks.Add(new EmailDocumentBlock { Id = Guid.NewGuid().ToString("N"), Type = "text", Text = cell.TextContent });
                else
                {
                    foreach (var child in cell.Children) column.Blocks.Add(Native(child) ?? Preserve(child.OuterHtml));
                    if (cell.ChildNodes.Any(node => node.NodeType == NodeType.Text && !string.IsNullOrWhiteSpace(node.TextContent))) return null;
                }
                layout.Columns.Add(column);
            }
            return layout;
        }
        var styles = (element.GetAttribute("style") ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Select(value => value.Split(':', 2)).Where(value => value.Length == 2)
            .GroupBy(value => value[0].Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.Last()[1].Trim(), StringComparer.OrdinalIgnoreCase);
        if (styles.Keys.Any(property => property is not ("color" or "background-color" or "font-size" or "text-align" or "padding" or "text-decoration"))) return null;
        var block = new EmailDocumentBlock { Id = Guid.NewGuid().ToString("N"), Text = element.TextContent };
        foreach (var style in styles)
        {
            if (style.Key is "color" or "background-color")
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(style.Value, "^#[a-fA-F0-9]{6}$")) return null;
                if (style.Key == "color") block.Color = style.Value; else block.Background = style.Value;
            }
            else if (style.Key == "text-align")
            {
                if (style.Value is not ("left" or "center" or "right")) return null;
                block.Align = style.Value;
            }
            else if (style.Key is "font-size" or "padding")
            {
                if (!style.Value.EndsWith("px") || !int.TryParse(style.Value[..^2], out int pixels)) return null;
                if (style.Key == "font-size") { if (pixels is < 10 or > 48) return null; block.FontSize = pixels; }
                else { if (pixels is < 0 or > 64) return null; block.Padding = pixels; }
            }
            else if (style.Value != "none") return null;
        }
        switch (element.LocalName)
        {
            case "h1": case "h2": case "h3": case "h4": case "h5": case "h6":
                if (element.Children.Length != 0) return null;
                block.Type = "heading";
                if (!styles.ContainsKey("font-size")) block.FontSize = element.LocalName == "h1" ? 32 : 24;
                break;
            case "p": case "span":
                if (element.Children.Length != 0) return null;
                block.Type = "text";
                break;
            case "img":
                block.Type = "image";
                block.Text = "";
                block.Url = element.GetAttribute("src") ?? "";
                block.Alt = element.GetAttribute("alt") ?? "";
                if (string.IsNullOrWhiteSpace(block.Url) || string.IsNullOrWhiteSpace(block.Alt)) return null;
                if (int.TryParse(element.GetAttribute("width"), out int width)) block.Width = Math.Clamp(width, 40, 600);
                break;
            case "a":
                if (element.Children.Length != 0 || string.IsNullOrWhiteSpace(block.Text)) return null;
                block.Url = element.GetAttribute("href") ?? "";
                if (!EmailDocumentRenderer.SafeUrl(block.Url)) return null;
                if (styles.ContainsKey("background-color"))
                {
                    block.Type = "button";
                    (block.Color, block.Background) = (block.Background, block.Color);
                }
                else if (new[] { "facebook.com", "instagram.com", "linkedin.com", "youtube.com" }.Any(host =>
                    new Uri(block.Url).Host.Equals(host, StringComparison.OrdinalIgnoreCase) || new Uri(block.Url).Host.Equals("www." + host, StringComparison.OrdinalIgnoreCase)))
                    block.Type = "social-links";
                else return null;
                break;
            case "hr": block.Type = "divider"; block.Text = ""; break;
            default: return null;
        }
        return block;
    }
}
