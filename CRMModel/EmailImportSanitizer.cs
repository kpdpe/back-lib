using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using ScanPay.Artifact.Model;
using System;
using System.Collections.Generic;
using System.Linq;
namespace ScanPay.CRM.Model;
public sealed record SanitizedEmailImport(string Html, IReadOnlyList<string> Warnings);
public static class EmailImportSanitizer
{
    public static SanitizedEmailImport Sanitize(string html, Uri baseUri = null)
    {
        var result = HtmlArtifactSanitizer.Sanitize(html, baseUri);
        return new(result.Html, result.Warnings);
    }
    public static string Declarations(string css, HashSet<string> warnings) => HtmlArtifactSanitizer.Declarations(css, warnings);
    public static string Stylesheet(string css, HashSet<string> warnings, int depth = 0) => HtmlArtifactSanitizer.Stylesheet(css, warnings, depth);
    public static string RenderFragment(string html, EmailMergeContext merge)
    {
        var document = new HtmlParser().ParseDocument(Sanitize(html).Html);
        void ResolveText(INode node)
        {
            foreach (var child in node.ChildNodes.ToArray())
            {
                if (child.NodeType == NodeType.Text && node is IElement parent && parent.LocalName is not ("style" or "title"))
                    child.TextContent = EmailMergeFields.Resolve(child.TextContent, merge);
                else ResolveText(child);
            }
        }
        ResolveText(document.Body);
        return document.Head.InnerHtml + document.Body.InnerHtml;
    }
}
