using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Newtonsoft.Json;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model;

public sealed class EmailImportInput
{
    [JsonProperty("source")] public string Source { get; set; } = "html_paste";
    [JsonProperty("html")] public string Html { get; set; } = "";
    [JsonProperty("file_base64")] public string FileBase64 { get; set; } = "";
    [JsonProperty("filename")] public string Filename { get; set; } = "";
    [JsonProperty("entry_path")] public string EntryPath { get; set; } = "";
    [JsonProperty("url")] public string Url { get; set; } = "";
}

public sealed class EmailImportAsset
{
    public string OriginalPath { get; set; } = "";
    public string Digest { get; set; } = "";
    public byte[] Bytes { get; set; } = Array.Empty<byte>();
    public string Placeholder => "https://email-import.invalid/" + Digest + ".png";
}

public sealed class EmailImportBundle
{
    public string Source { get; set; } = "";
    public string OriginalHtml { get; set; } = "";
    public string Html { get; set; } = "";
    public List<string> Warnings { get; set; } = new();
    public List<string> Candidates { get; set; } = new();
    public List<EmailImportAsset> Assets { get; set; } = new();
    public long ExpiresAt { get; set; }
    public byte[] OriginalFileBytes { get; set; }
    public byte[] OriginalZipBytes { get; set; }
    public Dictionary<string, byte[]> SourceFiles { get; set; }
    public Dictionary<string, string> ManagedArtifacts { get; set; } = new();

    public string PreviewHtml()
    {
        string result = Html;
        foreach (var asset in Assets)
            result = result.Replace(asset.Placeholder, "data:image/png;base64," + Convert.ToBase64String(asset.Bytes), StringComparison.Ordinal);
        return result;
    }
}

public static class EmailImportPipeline
{
    public static async Task<EmailImportBundle> ProcessAsync(EmailImportInput input, CancellationToken cancellationToken = default)
    {
        if (input == null) throw new ArgumentException("An import source is required.");
        var bundle = new EmailImportBundle { Source = input.Source };
        string html;
        Uri baseUri = null;
        Dictionary<string, byte[]> files = null;
        switch (input.Source)
        {
            case "html_paste": html = input.Html; break;
            case "html_upload":
                if (!EmailImportAcquisition.IsHtmlPath(input.Filename)) throw new ArgumentException("Choose an .html or .htm file.");
                bundle.OriginalFileBytes = Decode(input.FileBase64, EmailImportAcquisition.MaximumHtmlBytes);
                html = EmailImportAcquisition.DecodeHtml(bundle.OriginalFileBytes);
                break;
            case "zip_upload":
                if (!input.Filename.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Choose a ZIP package.");
                bundle.OriginalZipBytes = Decode(input.FileBase64, EmailImportAcquisition.MaximumZipBytes);
                files = EmailImportAcquisition.ReadZip(bundle.OriginalZipBytes);
                bundle.SourceFiles = files;
                bundle.Candidates = files.Keys.Where(EmailImportAcquisition.IsHtmlPath).OrderBy(path => path, StringComparer.Ordinal).ToList();
                if (bundle.Candidates.Count > 1 && string.IsNullOrEmpty(input.EntryPath)) return bundle;
                string entry = bundle.Candidates.Count == 1 ? bundle.Candidates[0] : input.EntryPath;
                if (!bundle.Candidates.Contains(entry, StringComparer.OrdinalIgnoreCase)) throw new ArgumentException("Select an HTML document in this ZIP.");
                input.EntryPath = entry;
                bundle.OriginalFileBytes = files[entry];
                html = EmailImportAcquisition.DecodeHtml(files[entry]);
                break;
            case "url_import":
                (html, baseUri) = await EmailImportAcquisition.FetchHtmlAsync(input.Url, cancellationToken);
                bundle.Warnings.Add("External HTTPS images remain hosted by their owners; their availability was not verified.");
                break;
            default: throw new ArgumentException("Choose a supported import method.");
        }
        if (string.IsNullOrWhiteSpace(html) || Encoding.UTF8.GetByteCount(html) > EmailImportAcquisition.MaximumHtmlBytes)
            throw new ArgumentException("Provide a nonempty HTML document of at most 2 MB.");
        bundle.OriginalHtml = html;
        var parsed = new HtmlParser().ParseDocument(html);
        if (files != null)
        {
            foreach (var link in parsed.QuerySelectorAll("link[rel=stylesheet][href]").ToArray())
            {
                string path = ResolveLocal(input.EntryPath, link.GetAttribute("href"));
                if (path != null && files.TryGetValue(path, out var css) && path.EndsWith(".css", StringComparison.OrdinalIgnoreCase))
                {
                    var style = parsed.CreateElement("style");
                    style.TextContent = new UTF8Encoding(false, true).GetString(css);
                    link.Replace(style);
                }
                else bundle.Warnings.Add("A linked stylesheet could not be imported.");
            }
        }
        foreach (var image in parsed.QuerySelectorAll("img[src]"))
        {
            string source = image.GetAttribute("src");
            byte[] bytes = null;
            string path = source;
            if (source.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                int comma = source.IndexOf(',');
                if (comma > 0 && source[..comma].EndsWith(";base64", StringComparison.OrdinalIgnoreCase))
                    bytes = Decode(source[(comma + 1)..], EmailImportAcquisition.MaximumHtmlBytes);
            }
            else if (files != null)
            {
                path = ResolveLocal(input.EntryPath, source);
                if (path != null) files.TryGetValue(path, out bytes);
            }
            if (bytes == null) continue;
            var asset = NormalizeImage(bytes, path.StartsWith("data:", StringComparison.OrdinalIgnoreCase) ? "embedded-image" : path);
            if (bundle.Assets.All(existing => existing.Digest != asset.Digest)) bundle.Assets.Add(asset);
            if (bundle.Assets.Sum(item => item.Bytes.Length) > 3 * 1024 * 1024)
                throw new ArgumentException("Referenced images exceed 3 MB after normalization. Resize them before importing.");
            image.SetAttribute("src", asset.Placeholder);
        }
        var result = EmailImportSanitizer.Sanitize(parsed.DocumentElement.OuterHtml, baseUri);
        bundle.Html = result.Html;
        bundle.Warnings.AddRange(result.Warnings);
        if (bundle.Assets.Count > 0) bundle.Warnings.Add("Imported images are normalized to static PNG; animation and metadata are not retained.");
        return bundle;
    }

    public static string ResolveLocal(string entry, string reference)
    {
        if (string.IsNullOrWhiteSpace(reference) || Uri.TryCreate(reference, UriKind.Absolute, out _) || reference.StartsWith("//")) return null;
        if (reference.Contains('\\') || reference.Contains('%') || reference.Contains(':') || reference.Any(char.IsControl)) return null;
        var parts = entry.Split('/').SkipLast(1).ToList();
        foreach (string part in reference.Split('?', '#')[0].Split('/'))
        {
            if (part is "" or ".") continue;
            if (part == "..")
            {
                if (parts.Count == 0) return null;
                parts.RemoveAt(parts.Count - 1);
            }
            else parts.Add(part);
        }
        return string.Join('/', parts);
    }

    private static byte[] Decode(string base64, int maximum)
    {
        if (base64 == null || base64.Length > (maximum + 2L) / 3 * 4) throw new ArgumentException("The upload exceeds the size limit.");
        try
        {
            byte[] bytes = Convert.FromBase64String(base64);
            if (bytes.Length > maximum) throw new ArgumentException("The upload exceeds the size limit.");
            return bytes;
        }
        catch (FormatException) { throw new ArgumentException("The uploaded file could not be decoded."); }
    }

    public static EmailImportAsset NormalizeImage(byte[] bytes, string path)
    {
        using var data = SKData.CreateCopy(bytes);
        using var codec = SKCodec.Create(data);
        if (codec == null || codec.EncodedFormat is not (SKEncodedImageFormat.Png or SKEncodedImageFormat.Jpeg or SKEncodedImageFormat.Gif or SKEncodedImageFormat.Webp))
            throw new ArgumentException("The package contains an invalid or unsupported image.");
        if (codec.Info.Width <= 0 || codec.Info.Height <= 0 || codec.Info.Width > 6000 || codec.Info.Height > 6000 ||
            (long)codec.Info.Width * codec.Info.Height > 12_000_000)
            throw new ArgumentException("An image exceeds 6,000 pixels per side or 12 megapixels.");
        var info = new SKImageInfo(codec.Info.Width, codec.Info.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var bitmap = new SKBitmap(info);
        if (codec.GetPixels(info, bitmap.GetPixels()) != SKCodecResult.Success)
            throw new ArgumentException("The package contains an incomplete image.");
        using var encoded = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        if (encoded == null || encoded.Size > 3 * 1024 * 1024) throw new ArgumentException("An image is too large after normalization.");
        byte[] clean = encoded.ToArray();
        return new EmailImportAsset { OriginalPath = path, Bytes = clean, Digest = Convert.ToHexString(SHA256.HashData(clean)).ToLowerInvariant() };
    }
}
