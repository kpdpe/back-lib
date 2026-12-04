using Amazon.Lambda.Core;
using Amazon.S3;
using Amazon.S3.Model;
using Newtonsoft.Json;
using ScanPay.Artifact.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model;

/// <summary>Existing import workflow backed by shared private artifact storage and verified CloudFront delivery.</summary>
public sealed class EmailImportStore : IDisposable
{
    private readonly AmazonS3Client s3 = new();
    private readonly ArtifactStore artifacts;
    private readonly string organization;
    private readonly string runway;
    private string Bucket => artifacts.Settings.Bucket;
    public EmailImportStore(string organization, ILambdaContext context, string actor = "authorized-crm-service")
    {
        this.organization = organization;
        runway = AWSBaseClass.GetAlias(context);
        artifacts = new ArtifactStore(new ArtifactScope("organization", organization, runway, actor), context);
    }

    private string SessionKey(string session)
    {
        if (!Regex.IsMatch(session ?? "", "^[a-f0-9]{32}$")) throw new ArgumentException("Invalid import session.");
        return $"internal/sessions/organizations/{organization}/{session}.json";
    }

    public async Task RequireRateSlotAsync(string operation)
    {
        if (operation is not ("preview" or "convert")) return;
        try
        {
            await s3.PutObjectAsync(new PutObjectRequest { BucketName = Bucket,
                Key = $"internal/rate/organizations/{organization}/{operation}/{DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 6}.json",
                ContentBody = "{}", ContentType = "application/json", IfNoneMatch = "*", ServerSideEncryptionMethod = ServerSideEncryptionMethod.AES256 });
        }
        catch (AmazonS3Exception error) when (error.StatusCode == HttpStatusCode.PreconditionFailed)
        { throw new ArgumentException("Please wait six seconds before starting another import or conversion."); }
    }

    public async Task<string> CreateSessionAsync(EmailImportBundle bundle, string session = null)
    {
        session ??= Guid.NewGuid().ToString("N");
        SessionKey(session);
        bundle.ExpiresAt = DateTimeOffset.UtcNow.AddHours(24).ToUnixTimeSeconds();
        bundle.ManagedArtifacts ??= new Dictionary<string, string>();
        byte[] originalBytes = bundle.OriginalFileBytes?.Length > 0 ? bundle.OriginalFileBytes : Encoding.UTF8.GetBytes(bundle.OriginalHtml);
        var original = await artifacts.UploadAsync(session, "original-html", "original.html", "text/html; charset=" + ArtifactStore.TextCharset(originalBytes),
            originalBytes, "email-templates", session);
        bundle.ManagedArtifacts["original"] = original.DocumentID;
        if (bundle.OriginalZipBytes?.Length > 0)
        {
            var zip = await artifacts.UploadAsync(session, "original-zip", "source.zip", "application/zip", bundle.OriginalZipBytes, "email-templates", session);
            bundle.ManagedArtifacts["zip"] = zip.DocumentID;
        }
        foreach (var source in bundle.SourceFiles ?? new Dictionary<string, byte[]>())
        {
            string extension = Path.GetExtension(source.Key).ToLowerInvariant();
            if (extension != ".css") continue;
            var css = await artifacts.UploadAsync(session, "original-css-" + source.Key, Path.GetFileName(source.Key),
                "text/css; charset=" + ArtifactStore.TextCharset(source.Value), source.Value, "email-templates", session);
            bundle.ManagedArtifacts["css:" + source.Key] = css.DocumentID;
        }
        foreach (var image in bundle.Assets)
        {
            var asset = await artifacts.UploadAsync(session, "image-" + image.Digest, image.Digest + ".png", "image/png", image.Bytes,
                "email-assets", image.Digest, "public", "email-delivery");
            bundle.Html = bundle.Html.Replace(image.Placeholder, asset.Url, StringComparison.Ordinal);
            bundle.ManagedArtifacts["image:" + image.Digest] = asset.DocumentID;
        }
        var processed = await artifacts.UploadAsync(session, "processed-html", "template.html", "text/html; charset=utf-8",
            Encoding.UTF8.GetBytes(bundle.Html), "email-templates", session, dependencies: bundle.ManagedArtifacts.Values);
        bundle.ManagedArtifacts["processed"] = processed.DocumentID;
        var manifest = await artifacts.UploadAsync(session, "manifest", "manifest.json", "application/json",
            Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new { source = bundle.Source, artifacts = bundle.ManagedArtifacts, warnings = bundle.Warnings })),
            "email-templates", session, dependencies: bundle.ManagedArtifacts.Values);
        bundle.ManagedArtifacts["manifest"] = manifest.DocumentID;
        // Do not retain image/base64 source duplicates in the session. Permanent managed records own the bytes.
        bundle.Assets.Clear(); bundle.OriginalFileBytes = null; bundle.OriginalZipBytes = null; bundle.SourceFiles = null;
        await WriteSessionAsync(session, bundle);
        return session;
    }

    private Task WriteSessionAsync(string session, EmailImportBundle bundle) => s3.PutObjectAsync(new PutObjectRequest {
        BucketName = Bucket, Key = SessionKey(session), ContentBody = JsonConvert.SerializeObject(bundle),
        ContentType = "application/json", ServerSideEncryptionMethod = ServerSideEncryptionMethod.AES256 });

    public async Task<EmailImportBundle> ReadSessionAsync(string session)
    {
        using var response = await s3.GetObjectAsync(Bucket, SessionKey(session));
        var bundle = JsonConvert.DeserializeObject<EmailImportBundle>(Encoding.UTF8.GetString(
            await ArtifactDelivery.ReadBoundedAsync(response.ResponseStream, 12 * 1024 * 1024)));
        if (bundle == null || bundle.ExpiresAt < DateTimeOffset.UtcNow.ToUnixTimeSeconds())
            throw new ArgumentException("Import session expired. Import the document again.");
        // Scope-check persistent metadata as well as the internal session path.
        await artifacts.GetAsync(bundle.ManagedArtifacts["original"]);
        return bundle;
    }

    public Task CancelAsync(string session) => s3.DeleteObjectAsync(Bucket, SessionKey(session));

    public async Task<(string Html, string EditorJson, string SnapshotKey, string Manifest)> CommitAsync(string session, string editedHtml, string editorJson)
    {
        var bundle = await ReadSessionAsync(session);
        string html = EmailImportSanitizer.Sanitize(editedHtml).Html;
        if (html.Contains("email-import.invalid", StringComparison.Ordinal) || editorJson?.Contains("email-import.invalid", StringComparison.Ordinal) == true)
            throw new ArgumentException("An imported image is unresolved. Retry the import.");
        string revision = ManagedArtifact.Hash(Encoding.UTF8.GetBytes(html + "\n" + editorJson));
        var processed = await artifacts.UploadAsync(session + ":" + revision, "processed", "template.html", "text/html; charset=utf-8",
            Encoding.UTF8.GetBytes(html), "email-templates", session, dependencies: bundle.ManagedArtifacts.Values,
            previousArtifactId: bundle.ManagedArtifacts["processed"]);
        bundle.ManagedArtifacts["saved-processed"] = processed.DocumentID;
        if (!string.IsNullOrEmpty(editorJson))
        {
            var editor = await artifacts.UploadAsync(session + ":" + revision, "editor", "editor.json", "application/json",
                Encoding.UTF8.GetBytes(editorJson), "email-templates", session, dependencies: bundle.ManagedArtifacts.Values);
            bundle.ManagedArtifacts["editor"] = editor.DocumentID;
        }
        await WriteSessionAsync(session, bundle);
        return (html, editorJson, bundle.ManagedArtifacts["original"], JsonConvert.SerializeObject(new { artifacts = bundle.ManagedArtifacts }));
    }

    public async Task<string> SaveHtmlAsync(string html)
    {
        string digest = ManagedArtifact.Hash(Encoding.UTF8.GetBytes(html));
        var result = await artifacts.UploadAsync(digest, "processed", "template.html", "text/html; charset=utf-8",
            Encoding.UTF8.GetBytes(html), "email-templates", digest);
        return result.DocumentID;
    }

    public async Task<string> ReadHtmlAsync(string reference) => Encoding.UTF8.GetString(await ReadReferenceAsync(reference, "documents"));
    public async Task<string> ReadOriginalAsync(string reference) => EmailImportAcquisition.DecodeHtml(await ReadReferenceAsync(reference, "snapshots"));
    private async Task<byte[]> ReadReferenceAsync(string reference, string legacyKind)
    {
        if (reference.StartsWith("artifact-", StringComparison.Ordinal)) return await artifacts.ReadAsync(reference);
        string prefix = $"email-import/{runway}/{organization}/{legacyKind}/";
        if (!reference.StartsWith(prefix, StringComparison.Ordinal) || !Regex.IsMatch(reference[prefix.Length..], "^[a-f0-9]{64}\\.html$"))
            throw new UnauthorizedAccessException("Artifact is not available to this organization.");
        string legacyBucket = Environment.GetEnvironmentVariable("EMAIL_IMPORT_PRIVATE_BUCKET");
        if (string.IsNullOrWhiteSpace(legacyBucket)) throw new ArgumentException("Legacy import storage is unavailable.");
        using var result = await s3.GetObjectAsync(legacyBucket, reference);
        return await ArtifactDelivery.ReadBoundedAsync(result.ResponseStream, EmailImportAcquisition.MaximumHtmlBytes);
    }

    public void Dispose() { s3.Dispose(); artifacts.Dispose(); }
}
