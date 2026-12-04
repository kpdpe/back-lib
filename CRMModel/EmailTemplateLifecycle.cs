using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.CRM.Model;

/// <summary>Published snapshots share the existing table and are excluded from the library index results.</summary>
public static class EmailTemplateLifecycle
{
    public static void RequireVisibleVersion(string organizationId, CRMEmailTemplateDb root, CRMEmailTemplateDb snapshot)
    {
        if (string.IsNullOrWhiteSpace(organizationId) || root == null || snapshot == null ||
            (root.OrganizationID != organizationId && root.OrganizationID != AppConfigSettings.MASTER_ACCOUNT_ID) ||
            snapshot.OrganizationID != root.OrganizationID || snapshot.EditorParentID != root.EmailTemplateID ||
            !string.IsNullOrWhiteSpace(root.EditorParentID) || snapshot.EditorPublishedVersion < 1 ||
            snapshot.EditorPublishedVersion > root.EditorPublishedVersion || snapshot.EditorStatus != "published" ||
            snapshot.EmailTemplateID != VersionId(root.EmailTemplateID, snapshot.EditorPublishedVersion))
            throw ResponseStatusFactory.Forbidden("Published version is unavailable to this organization.");
    }

    public static string VersionId(string templateId, long version)
    {
        if (string.IsNullOrWhiteSpace(templateId) || version < 1)
            throw ResponseStatusFactory.BadRequest("A template and published version are required.");
        return "email-version:" + templateId + ":" + version.ToString(CultureInfo.InvariantCulture);
    }

    public static TransactWriteItemsRequest PublishRequest(CRMEmailTemplateDb draft, long expectedRevision, EmailDocument resolvedDocument = null)
    {
        if (draft.EditorRevision != expectedRevision || !string.IsNullOrWhiteSpace(draft.EditorParentID) || draft.EditorJson == null || draft.EditorStatus == "archived")
            throw ResponseStatusFactory.Conflict("Reload the editable draft before publishing.");
        var document = resolvedDocument ?? EmailDocumentRenderer.Parse(draft.EditorJson);
        if (!EmailDocumentRenderer.AllBlocks(document).Any(block => block.Type is not ("columns" or "divider" or "spacer") && (!string.IsNullOrWhiteSpace(block.Text) || !string.IsNullOrWhiteSpace(block.Url) || EmailDocumentRenderer.ResourceKinds.ContainsKey(block.Type))) || string.IsNullOrWhiteSpace(draft.Subject))
            throw ResponseStatusFactory.BadRequest("Publishing requires a subject and email content.");
        var snapshot = DbCRUD<CRMEmailTemplateDb>.FromStorageAttributes(DbCRUD<CRMEmailTemplateDb>.ToStorageAttributes(draft));
        long version = checked(draft.EditorPublishedVersion + 1);
        snapshot.EmailTemplateID = VersionId(draft.EmailTemplateID, version);
        snapshot.EditorParentID = draft.EmailTemplateID;
        snapshot.EditorPublishedVersion = version;
        snapshot.EditorPublishedID = snapshot.EmailTemplateID;
        snapshot.EditorStatus = "published";
        snapshot.ActionSection = draft.ActionSection ?? CRMOperation.EditorActionSection(document);
        snapshot.Message = EmailDocumentRenderer.Render(document);
        snapshot.PlainText = EmailDocumentRenderer.PlainText(document);
        snapshot.LastUpdate = DateTime.UtcNow;
        // The validated snapshot is eligible only through the published custom CRM send path.
        snapshot.Sendable = true;
        return new TransactWriteItemsRequest
        {
            TransactItems = new List<TransactWriteItem>
            {
                new() { Put = new Put {
                    TableName = "CRMEmailTemplate",
                    Item = DbCRUD<CRMEmailTemplateDb>.ToStorageAttributes(snapshot),
                    ConditionExpression = "attribute_not_exists(EmailTemplateID)"
                } },
                new() { Update = new Amazon.DynamoDBv2.Model.Update {
                    TableName = "CRMEmailTemplate",
                    Key = new() { ["EmailTemplateID"] = new AttributeValue(draft.EmailTemplateID) },
                    ConditionExpression = "OrganizationID = :org AND EditorRevision = :expected",
                    UpdateExpression = "SET ActionSection = :actions, Sendable = :sendable, EditorRevision = :next, EditorStatus = :status, EditorPublishedVersion = :version, EditorPublishedID = :snapshot, #message = :html, PlainText = :plain, LastUpdate = :updated",
                    ExpressionAttributeNames = new() { ["#message"] = "Message" },
                    ExpressionAttributeValues = new() {
                        [":org"] = new AttributeValue(draft.OrganizationID),
                        [":expected"] = new AttributeValue { N = expectedRevision.ToString(CultureInfo.InvariantCulture) },
                        [":next"] = new AttributeValue { N = checked(expectedRevision + 1).ToString(CultureInfo.InvariantCulture) },
                        [":status"] = new AttributeValue("published"),
                        [":sendable"] = new AttributeValue { BOOL = true },
                        [":actions"] = DbCRUD<CRMEmailTemplateDb>.ToStorageAttributes(snapshot)[nameof(CRMEmailTemplateDb.ActionSection)],
                        [":version"] = new AttributeValue { N = version.ToString(CultureInfo.InvariantCulture) },
                        [":snapshot"] = new AttributeValue(snapshot.EmailTemplateID),
                        [":html"] = new AttributeValue(snapshot.Message),
                        [":plain"] = new AttributeValue(snapshot.PlainText),
                        [":updated"] = DbCRUD<CRMEmailTemplateDb>.ToStorageAttributes(snapshot)[nameof(CRMEmailTemplateDb.LastUpdate)]
                    }
                } }
            }
        };
    }
}

public partial class CRMOperation
{
    private static async Task ApplyEditorLifecycleAsync(string organizationId, CRMEmailTemplate template,
        CRMEmailTemplateDb saved, ILambdaContext context)
    {
        RequireTemplateOwner(organizationId, saved);
        if (saved.EditorJson == null || !string.IsNullOrWhiteSpace(saved.EditorParentID) || saved.EditorRevision != template.EditorRevision)
            throw ResponseStatusFactory.Conflict("Reload the structured draft before changing its status.");
        if (template.EditorOperation == "publish")
        {
            var document = EmailDocumentRenderer.Parse(saved.EditorJson);
            await EmailDocumentResources.ResolveAsync(document, organizationId, context);
            saved.ActionSection = await FormatCallToActionSectionAsync(EditorActionSection(document), context);
            using var client = DbCRUD<CRMEmailTemplateDb>.DBClient(context);
            try { await client.TransactWriteItemsAsync(EmailTemplateLifecycle.PublishRequest(saved, template.EditorRevision, document)); }
            catch (TransactionCanceledException)
            {
                throw ResponseStatusFactory.Conflict("This template changed during publication. Reload before retrying.");
            }
        }
        else
        {
            var changes = new Dictionary<string, object> { [nameof(CRMEmailTemplateDb.LastUpdate)] = DateTime.UtcNow };
            if (template.EditorOperation == "archive") changes[nameof(CRMEmailTemplateDb.EditorStatus)] = "archived";
            else if (template.EditorOperation == "restore")
            {
                var snapshot = await DbCRUD<CRMEmailTemplateDb>.ReadConsistentAsync(
                    EmailTemplateLifecycle.VersionId(saved.EmailTemplateID, template.EditorRestoreVersion), context);
                if (snapshot == null || snapshot.OrganizationID != organizationId || snapshot.EditorParentID != saved.EmailTemplateID)
                    throw ResponseStatusFactory.Forbidden("Published version is unavailable to this organization.");
                var document = EmailDocumentRenderer.Parse(snapshot.EditorJson);
                changes[nameof(CRMEmailTemplateDb.EditorJson)] = EmailDocumentRenderer.Serialize(document);
                changes[nameof(CRMEmailTemplateDb.Message)] = snapshot.Message;
                changes[nameof(CRMEmailTemplateDb.PlainText)] = snapshot.PlainText;
                changes[nameof(CRMEmailTemplateDb.Subject)] = snapshot.Subject;
                changes[nameof(CRMEmailTemplateDb.ActionSection)] = snapshot.ActionSection;
                changes[nameof(CRMEmailTemplateDb.Description)] = snapshot.Description;
                changes[nameof(CRMEmailTemplateDb.EditorCategory)] = snapshot.EditorCategory;
                changes[nameof(CRMEmailTemplateDb.HideTopBanner)] = snapshot.HideTopBanner;
                changes[nameof(CRMEmailTemplateDb.EditorStatus)] = "draft";
            }
            else if (template.EditorOperation == "unarchive") changes[nameof(CRMEmailTemplateDb.EditorStatus)] = "draft";
            else throw ResponseStatusFactory.BadRequest("Unsupported template operation.");
            if (!await DbCRUD<CRMEmailTemplateDb>.TryUpdateVersionedAsync(saved.EmailTemplateID,
                nameof(CRMEmailTemplateDb.EditorRevision), saved.EditorRevision, changes, context))
                throw ResponseStatusFactory.Conflict("This template changed. Reload before retrying.");
        }
        await RefreshEmailTemplateCacheAsync(organizationId, context, false, saved.EmailTemplateID);
    }
}
