using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.CRM.Model;

public partial class CRMOperation
{
    public static void RequireTemplateOwner(string organizationId, CRMEmailTemplateDb saved)
    {
        if (saved == null || saved.IsDeleted)
            throw ResponseStatusFactory.BadRequest("Email template was not found.");
        if (string.IsNullOrWhiteSpace(organizationId) || saved.OrganizationID != organizationId ||
            saved.OrganizationID == AppConfigSettings.MASTER_ACCOUNT_ID)
            throw ResponseStatusFactory.Forbidden("Template is not editable by this organization. Duplicate global templates first.");
    }

    private static EmailDocument ValidateEditorTemplate(CRMEmailTemplate template, bool allowUnboundResources = false)
    {
        if (template.Description?.Length > 4000 || template.EditorCategory?.Length > 80)
            throw ResponseStatusFactory.BadRequest("Description or category exceeds the supported length.");
        if (template.TemplateType != "custom" || !string.IsNullOrWhiteSpace(template.ResourceID))
            throw ResponseStatusFactory.BadRequest("Structured documents require a custom template without a linked newsletter.");
        try
        {
            var document = EmailDocumentRenderer.Parse(template.EditorJson, allowUnboundResources);
            template.ActionSection = EditorActionSection(document, allowUnboundResources);
            return document;
        }
        catch (Exception error) when (error is ArgumentException || error is JsonException)
        {
            throw ResponseStatusFactory.BadRequest(error.Message);
        }
    }

    public static CallToActionSection EditorActionSection(EmailDocument document, bool allowUnboundResources = false)
    {
        EmailDocumentRenderer.Validate(document, allowUnboundResources);
        return new CallToActionSection
        {
            Title = "",
            Actions = EmailDocumentRenderer.AllBlocks(document).Where(block => block.CallToAction != null)
                .Select(block => new CallToAction
                {
                    Name = block.CallToAction.Name, Description = block.CallToAction.Description,
                    ActionLabel = block.CallToAction.ActionLabel, ActionUrl = block.CallToAction.ActionUrl,
                    ActionID = block.CallToAction.ActionId, Trackable = block.CallToAction.Trackable
                }).ToList()
        };
    }

    public static void RequireEditorUpdate(string organizationId, CRMEmailTemplate template, CRMEmailTemplateDb saved)
    {
        RequireTemplateOwner(organizationId, saved);
        if (!string.IsNullOrWhiteSpace(saved.EditorParentID) || saved.EditorStatus == "archived")
            throw ResponseStatusFactory.Conflict("Published snapshots and archived templates are read-only. Restore to a draft first.");
        if (template.EditorJson == null || template.EditorRevision != saved.EditorRevision)
            throw ResponseStatusFactory.Conflict("This template changed. Reload and compare your draft before saving; your changes were not applied.");
        if (saved.EditorJson == null)
            throw ResponseStatusFactory.BadRequest("Legacy HTML must be preserved. Create a new structured template instead.");
    }

    private static async Task UpdateEditorTemplateAsync(string organizationId, string templateId,
        CRMEmailTemplate template, CRMEmailTemplateDb saved, ILambdaContext context)
    {
        RequireEditorUpdate(organizationId, template, saved);
        if (!string.IsNullOrWhiteSpace(template.TemplateKind) &&
            template.TemplateKind is not ("content" or "design" or "composed"))
            throw ResponseStatusFactory.BadRequest("Unsupported template kind.");
        // Reusable design copies may retain empty resource slots until used for a send.
        bool allowUnboundResources = saved.EditorSource == "design-copy";
        var document = ValidateEditorTemplate(template, allowUnboundResources);
        await EmailDocumentResources.ResolveAsync(document, organizationId, context, allowUnboundResources: allowUnboundResources);
        if (string.IsNullOrWhiteSpace(template.Name) || template.Name.Length > 200 || template.Subject?.Length > 500)
            throw ResponseStatusFactory.BadRequest("A template name (up to 200 characters) and subject (up to 500 characters) are required.");
        if (template.Name != saved.Name && await EmailTemplateExistsAsync(organizationId, template.Name, context))
            throw ResponseStatusFactory.Conflict("A template with this name already exists.");
        var actionSection = await FormatCallToActionSectionAsync(template.ActionSection, context);
        var changes = new Dictionary<string, object>
        {
            [nameof(CRMEmailTemplateDb.TemplateKind)] = string.IsNullOrWhiteSpace(template.TemplateKind)
                ? (string.IsNullOrWhiteSpace(saved.TemplateKind) ? "composed" : saved.TemplateKind) : template.TemplateKind,
            [nameof(CRMEmailTemplateDb.ActionSection)] = actionSection,
            [nameof(CRMEmailTemplateDb.EditorStatus)] = "draft",
            [nameof(CRMEmailTemplateDb.Sendable)] = false,
            [nameof(CRMEmailTemplateDb.EditorCategory)] = template.EditorCategory ?? "general-outreach",
            [nameof(CRMEmailTemplateDb.EditorJson)] = EmailDocumentRenderer.Serialize(document, allowUnboundResources),
            [nameof(CRMEmailTemplateDb.EditorSchemaVersion)] = document.SchemaVersion,
            [nameof(CRMEmailTemplateDb.Message)] = EmailDocumentRenderer.Render(document, allowUnboundResources: allowUnboundResources),
            [nameof(CRMEmailTemplateDb.PlainText)] = EmailDocumentRenderer.PlainText(document, allowUnboundResources: allowUnboundResources),
            [nameof(CRMEmailTemplateDb.Name)] = template.Name,
            [nameof(CRMEmailTemplateDb.Subject)] = template.Subject ?? "",
            [nameof(CRMEmailTemplateDb.Description)] = template.Description ?? "",
            [nameof(CRMEmailTemplateDb.LastUpdate)] = DateTime.UtcNow,
            [nameof(CRMEmailTemplateDb.HideTopBanner)] = template.HideTopBanner ?? saved.HideTopBanner
        };
        if (!await DbCRUD<CRMEmailTemplateDb>.TryUpdateVersionedAsync(templateId,
            nameof(CRMEmailTemplateDb.EditorRevision), saved.EditorRevision, changes, context))
            throw ResponseStatusFactory.Conflict("Another editor saved this template. Reload and compare your changes before retrying.");
        await RefreshEmailTemplateCacheAsync(organizationId, context, false, templateId);
    }
}
