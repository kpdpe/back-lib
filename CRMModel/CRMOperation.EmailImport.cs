using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using System;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.CRM.Model;

public partial class CRMOperation
{
    private static async Task RetainImportedArtifactsAsync(string organization, CRMEmailTemplateDb template, ILambdaContext context)
    {
        using var store = new ScanPay.Artifact.Model.ArtifactStore(new ScanPay.Artifact.Model.ArtifactScope(
            "organization", organization, GetAlias(context), "authorized-crm-service"), context);
        var ids = new System.Collections.Generic.HashSet<string>();
        if (!string.IsNullOrEmpty(template.HtmlDocumentKey)) ids.Add(template.HtmlDocumentKey);
        if (!string.IsNullOrEmpty(template.ImportSnapshotKey)) ids.Add(template.ImportSnapshotKey);
        if (!string.IsNullOrEmpty(template.AssetManifestJson))
        {
            var manifest = Newtonsoft.Json.Linq.JObject.Parse(template.AssetManifestJson)["artifacts"] as Newtonsoft.Json.Linq.JObject;
            if (manifest != null) foreach (var pair in manifest) if (pair.Value?.Type == Newtonsoft.Json.Linq.JTokenType.String) ids.Add((string)pair.Value);
        }
        foreach (string id in ids) if (id.StartsWith("artifact-", StringComparison.Ordinal))
            await store.AddReferenceAsync(id, "email-template:" + template.EmailTemplateID);
    }

    private static async Task PrepareImportedTemplateAsync(string organization, CRMEmailTemplate template,
        CRMEmailTemplateDb saved, bool trustedDuplicate, ILambdaContext context)
    {
        if (template == null) return;
        try
        {
            if (saved != null)
            {
                if (!string.IsNullOrEmpty(template.ImportSessionId))
                    throw new ArgumentException("Import into a new template to preserve the existing original design.");
                template.ImportSource = saved.ImportSource;
                template.ImportSnapshotKey = saved.ImportSnapshotKey;
                template.AssetManifestJson = saved.AssetManifestJson;
                template.HtmlDocumentKey = saved.HtmlDocumentKey;
            }
            else if (!trustedDuplicate && string.IsNullOrEmpty(template.ImportSessionId))
            {
                if (!string.IsNullOrEmpty(template.ImportSource) || !string.IsNullOrEmpty(template.ImportSnapshotKey) ||
                    !string.IsNullOrEmpty(template.HtmlDocumentKey) || !string.IsNullOrEmpty(template.AssetManifestJson))
                    throw new ArgumentException("Import metadata requires a verified import session.");
            }
            if (!string.IsNullOrEmpty(template.ImportSessionId))
            {
                if (Environment.GetEnvironmentVariable("EMAIL_IMPORT_ENABLED") != "true")
                    throw new ArgumentException("HTML importing is not enabled in this environment yet.");
                if (string.IsNullOrWhiteSpace(template.Name) || template.Name.Length > 200 ||
                    template.Subject?.Length > 500 || template.EditorCategory?.Length > 80)
                    throw new ArgumentException("The template name, subject or category exceeds supported limits.");
                if (template.TemplateType != "custom" || !string.IsNullOrEmpty(template.ResourceID))
                    throw new ArgumentException("Imported designs require a custom template without a linked newsletter.");
                if (template.EditorJson != null) EmailDocumentRenderer.Parse(template.EditorJson);
                using var store = new EmailImportStore(organization, context);
                var bundle = await store.ReadSessionAsync(template.ImportSessionId);
                var committed = await store.CommitAsync(template.ImportSessionId, template.Message, template.EditorJson);
                template.Message = committed.Html;
                template.EditorJson = committed.EditorJson;
                template.ImportSource = bundle.Source;
                template.ImportSnapshotKey = committed.SnapshotKey;
                template.AssetManifestJson = committed.Manifest;
            }
            if (string.IsNullOrEmpty(template.ImportSource)) return;
            if (template.TemplateType != "custom" || !string.IsNullOrEmpty(template.ResourceID))
                throw new ArgumentException("Imported designs must remain custom templates without linked newsletters.");
            if (template.EditorJson == null)
            {
                using var store = new EmailImportStore(organization, context);
                if (string.IsNullOrWhiteSpace(template.Message) && saved != null)
                    template.Message = string.IsNullOrEmpty(saved.HtmlDocumentKey) ? saved.Message : await store.ReadHtmlAsync(saved.HtmlDocumentKey);
                template.Message = EmailImportSanitizer.Sanitize(template.Message).Html;
                // Keep ordinary bodies inline. Move large documents out of DynamoDB before persistence.
                template.HtmlDocumentKey = await store.SaveHtmlAsync(template.Message);
            }
        }
        catch (ArgumentException error) { throw ResponseStatusFactory.BadRequest(error.Message); }
    }
}
