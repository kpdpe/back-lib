using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model;

/// <summary>Bounded acquisition only. Never executes HTML or fetches linked resources.</summary>
public static class EmailImportAcquisition
{
    public static int MaximumHtmlBytes => Limit("EMAIL_IMPORT_HTML_BYTES", 2 * 1024 * 1024);
    public static int MaximumZipBytes => Limit("EMAIL_IMPORT_ZIP_BYTES", 4 * 1024 * 1024);
    public static int MaximumExtractedBytes => Limit("EMAIL_IMPORT_EXTRACTED_BYTES", 16 * 1024 * 1024);
    public static int MaximumEntries => Limit("EMAIL_IMPORT_ZIP_ENTRIES", 128);
    private static int Limit(string name, int maximum) => int.TryParse(Environment.GetEnvironmentVariable(name), out int value)
        ? Math.Clamp(value, 1, maximum) : maximum;

    public static async Task<byte[]> ReadBoundedAsync(Stream stream, int maximum, CancellationToken cancellationToken)
    {
        using var output = new MemoryStream();
        byte[] buffer = new byte[8192];
        int count;
        while ((count = await stream.ReadAsync(buffer.AsMemory(), cancellationToken)) != 0)
        {
            if (output.Length + count > maximum)
                throw new ArgumentException("The import exceeds the supported size limit.");
            output.Write(buffer, 0, count);
        }
        return output.ToArray();
    }

    public static string DecodeHtml(byte[] bytes)
    {
        if (bytes.Length == 0 || bytes.Length > MaximumHtmlBytes)
            throw new ArgumentException("Choose a nonempty HTML file of at most 2 MB.");
        Encoding encoding = new UTF8Encoding(false, true);
        int offset = 0;
        if (bytes.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf })) offset = 3;
        else if (bytes.AsSpan().StartsWith(new byte[] { 0xff, 0xfe }))
        {
            encoding = new UnicodeEncoding(false, true, true);
            offset = 2;
        }
        else if (bytes.AsSpan().StartsWith(new byte[] { 0xfe, 0xff }))
        {
            encoding = new UnicodeEncoding(true, true, true);
            offset = 2;
        }
        string html;
        try { html = encoding.GetString(bytes, offset, bytes.Length - offset); }
        catch (DecoderFallbackException)
        {
            throw new ArgumentException("Save this HTML file as UTF-8 or UTF-16 before importing.");
        }
        if (html.Any(character => char.IsControl(character) && character is not ('\r' or '\n' or '\t')) ||
            !html.Contains('<') || !html.Contains('>'))
            throw new ArgumentException("We couldn't import this file. Please check that it contains valid HTML.");
        return html;
    }

    public static Dictionary<string, byte[]> ReadZip(byte[] bytes)
    {
        if (bytes.Length == 0 || bytes.Length > MaximumZipBytes)
            throw new ArgumentException("Choose a ZIP file of at most 4 MB.");
        var result = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        using var input = new MemoryStream(bytes, false);
        using var archive = new ZipArchive(input, ZipArchiveMode.Read);
        if (archive.Entries.Count > MaximumEntries)
            throw new ArgumentException("The ZIP contains too many files.");
        long total = 0;
        foreach (var entry in archive.Entries)
        {
            string path = entry.FullName;
            ValidatePackagePath(path.TrimEnd('/'));
            int fileType = (entry.ExternalAttributes >> 16) & 0xf000;
            if (fileType != 0 && fileType != 0x8000 && fileType != 0x4000)
                throw new ArgumentException("Links and special files are not allowed in ZIP imports.");
            if (path.EndsWith('/')) continue;
            string extension = Path.GetExtension(path).ToLowerInvariant();
            if (extension is not (".html" or ".htm" or ".css" or ".png" or ".jpg" or ".jpeg" or ".gif" or ".webp"))
                throw new ArgumentException("The ZIP contains an unsupported file type.");
            total = checked(total + entry.Length);
            if (entry.Length > MaximumHtmlBytes || total > MaximumExtractedBytes ||
                entry.Length > Math.Max(1, entry.CompressedLength) * 100)
                throw new ArgumentException("The ZIP exceeds extraction or compression limits.");
            if (result.ContainsKey(path)) throw new ArgumentException("The ZIP contains duplicate file paths.");
            using var source = entry.Open();
            using var output = new MemoryStream();
            var buffer = new byte[8192];
            int count;
            while ((count = source.Read(buffer, 0, buffer.Length)) > 0)
            {
                if (output.Length + count > entry.Length || output.Length + count > MaximumHtmlBytes)
                    throw new ArgumentException("The ZIP entry exceeds its declared size.");
                output.Write(buffer, 0, count);
            }
            if (output.Length != entry.Length) throw new ArgumentException("The ZIP entry is incomplete.");
            result.Add(path, output.ToArray());
        }
        if (!result.Keys.Any(IsHtmlPath)) throw new ArgumentException("The ZIP must contain an HTML document.");
        return result;
    }

    public static bool IsHtmlPath(string path) =>
        path.EndsWith(".html", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".htm", StringComparison.OrdinalIgnoreCase);

    public static void ValidatePackagePath(string path)
    {
        var segments = path.Split('/');
        if (path.Length == 0 || path.Length > 240 || path.Contains('\\') || path.Contains(':') ||
            path.Contains('%') || path.Contains('?') || path.Contains('#') || path.Any(char.IsControl) ||
            segments.Length > 8 || segments.Any(part => part is "" or "." or ".." || part.EndsWith(' ') || part.EndsWith('.')))
            throw new ArgumentException("The ZIP contains an unsafe file path.");
    }

    public static Uri ValidateRemoteUri(string value) => ScanPay.Artifact.Model.ArtifactUrlPolicy.ValidateRemoteUri(value);
    public static bool IsPublicAddress(IPAddress address) => ScanPay.Artifact.Model.ArtifactUrlPolicy.IsPublicAddress(address);

    public static async Task<(string Html, Uri FinalUri)> FetchHtmlAsync(string value, CancellationToken cancellationToken = default)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(TimeSpan.FromSeconds(12));
        using var handler = new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            UseProxy = false,
            UseCookies = false,
            AutomaticDecompression = DecompressionMethods.None,
            ConnectTimeout = TimeSpan.FromSeconds(4),
            MaxResponseHeadersLength = 16,
            ConnectCallback = async (connection, token) =>
            {
                return await ConnectPublicAsync(connection.DnsEndPoint,
                    (host, cancellation) => Dns.GetHostAddressesAsync(host, cancellation), ConnectSocketAsync, token);
            }
        };
        using var client = new HttpClient(handler) { Timeout = Timeout.InfiniteTimeSpan };
        return await ReadRemoteAsync(value, client, deadline.Token);
    }

    internal static async Task<(string Html, Uri FinalUri)> ReadRemoteAsync(string value, HttpClient client, CancellationToken cancellationToken)
    {
        Uri uri = ValidateRemoteUri(value);
        for (int redirect = 0; redirect <= 3; redirect++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.Accept.ParseAdd("text/html");
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if ((int)response.StatusCode is 301 or 302 or 303 or 307 or 308)
            {
                if (redirect == 3 || response.Headers.Location == null)
                    throw new ArgumentException("The URL has too many redirects.");
                uri = ValidateRemoteUri(new Uri(uri, response.Headers.Location).AbsoluteUri);
                continue;
            }
            if (!response.IsSuccessStatusCode || response.Content.Headers.ContentType?.MediaType != "text/html" ||
                response.Content.Headers.ContentEncoding.Count != 0 || response.Content.Headers.ContentLength > MaximumHtmlBytes)
                throw new ArgumentException("The URL must return an HTML document of at most 2 MB.");
            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            return (DecodeHtml(await ReadBoundedAsync(stream, MaximumHtmlBytes, cancellationToken)), uri);
        }
        throw new ArgumentException("We couldn't retrieve the HTML from this URL.");
    }

    internal static async Task<Stream> ConnectPublicAsync(DnsEndPoint endpoint,
        Func<string, CancellationToken, Task<IPAddress[]>> resolve,
        Func<IPEndPoint, CancellationToken, Task<Stream>> connect, CancellationToken token)
    {
        var addresses = await resolve(endpoint.Host, token);
        if (endpoint.Port != 443 || addresses.Length == 0 || addresses.Any(address => !IsPublicAddress(address)))
            throw new ArgumentException("The URL must resolve exclusively to public internet addresses.");
        // The socket receives an IP endpoint, never a hostname that could resolve differently later.
        return await connect(new IPEndPoint(addresses[0], endpoint.Port), token);
    }

    private static async Task<Stream> ConnectSocketAsync(IPEndPoint endpoint, CancellationToken token)
    {
        var socket = new Socket(endpoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        try
        {
            await socket.ConnectAsync(endpoint, token);
            return new NetworkStream(socket, ownsSocket: true);
        }
        catch { socket.Dispose(); throw; }
    }
}
