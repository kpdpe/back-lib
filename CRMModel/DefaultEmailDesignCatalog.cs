using Amazon.Lambda.Core;
using Amazon.DynamoDBv2.Model;
using ScanPay.DataModel.Model;
using ScanPay.Organization.Model;
using ScanPay.Utility.Model.AWS;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model;

/// <summary>System designs stored in the existing CRMEmailTemplate table. No customer record is seeded.</summary>
public static class DefaultEmailDesignCatalog
{
    public sealed class Definition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Style { get; set; }
        public string Description { get; set; }
        public string Subject { get; set; }
        public int Version { get; set; }
        public JsonElement Document { get; set; }
    }

    public const string Prefix = "email-design-";
    public static readonly IReadOnlyList<Definition> Definitions = Load();
    public static string RecordId(string id, string runway) => Prefix + id + "-" + runway;
    public static bool IsDesign(string id) => id?.StartsWith(Prefix, StringComparison.Ordinal) == true;
    public static Definition Find(string id, string runway) => Definitions.SingleOrDefault(item => RecordId(item.Id, runway) == id)
        ?? throw new ArgumentException("The selected design is unavailable in this environment.");

    private static IReadOnlyList<Definition> Load()
    {
        var assembly = typeof(DefaultEmailDesignCatalog).Assembly;
        using var stream = assembly.GetManifestResourceStream(assembly.GetManifestResourceNames().Single(name => name.EndsWith(".DefaultEmailDesigns.json")));
        using var reader = new StreamReader(stream);
        var definitions = JsonSerializer.Deserialize<List<Definition>>(reader.ReadToEnd(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (definitions.Count != 30 || definitions.Select(item => item.Id).Distinct().Count() != 30)
            throw new InvalidOperationException("The default design catalog must contain 30 unique designs.");
        foreach (var definition in definitions) EmailDocumentRenderer.Validate(PreviewDocument(definition));
        return definitions;
    }

    public static EmailDocument Document(Definition definition) => JsonSerializer.Deserialize<EmailDocument>(definition.Document.GetRawText(),
        new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

    // Preview-only values are applied in memory. They are never persisted or copied to an organization.
    public static EmailDocument PreviewDocument(Definition definition)
    {
        var document = Document(definition);
        foreach (var block in EmailDocumentRenderer.AllBlocks(document))
        {
            if (block.CallToAction != null)
            {
                block.CallToAction = null;
                block.Type = "button";
                block.Url = "https://example.org/preview-only";
            }
            if (!EmailDocumentRenderer.ResourceKinds.ContainsKey(block.Type)) continue;
            block.ResourceId = "preview-only";
            block.Resource = new EmailBlockResource {
                Title = block.ResourceType == "event" ? "An Evening for Our Community" : block.ResourceType == "class" ? "Community Learning Workshop" : "A Place to Grow",
                Summary = "In this illustrative campaign, neighbors come together to create welcoming spaces for learning, connection, and shared possibility.",
                Url = "https://example.org/preview-only", Currency = "USD", Goal = 25000, Raised = 18250,
                DateLabel = "Sample: June 12, 2027 · 6:00 PM (America/Los_Angeles)", Location = "Sample: Community Hall",
                ImageUrl = "https://stage.gogiveanywhere.com/assets/cover-img.jpeg"
            };
        }
        return document;
    }

    public static CRMEmailTemplateDb Record(Definition definition, string runway) => new() {
        EmailTemplateID = RecordId(definition.Id, runway), OrganizationID = AppConfigSettings.MASTER_ACCOUNT_ID,
        TemplateKind = "design", DesignStyle = definition.Style, Name = definition.Name, Subject = definition.Subject,
        Description = definition.Description, EditorJson = definition.Document.GetRawText(), EditorSchemaVersion = 1,
        EditorRevision = definition.Version, EditorCategory = definition.Category, EditorSource = "system-design",
        EditorStatus = "draft", TemplateType = "custom", EmailType = "schedule", Sendable = false, Runway = runway,
        Hints = "Choose real channel resources and review the copy before saving. Preview examples are not copied."
    };

    public static async Task<Definition> ReadAsync(string id, ILambdaContext context)
    {
        string runway = AWSBaseClass.GetAlias(context);
        var known = Find(id, runway);
        var saved = await DbCRUD<CRMEmailTemplateDb>.ReadConsistentAsync(id, context);
        if (saved == null || saved.OrganizationID != AppConfigSettings.MASTER_ACCOUNT_ID || saved.Runway != runway || saved.EditorSource != "system-design")
            throw new ArgumentException("The system design is unavailable.");
        using var json = JsonDocument.Parse(saved.EditorJson);
        return new Definition { Id = known.Id, Name = saved.Name, Subject = saved.Subject, Description = saved.Description,
            Category = saved.EditorCategory, Style = saved.DesignStyle, Version = checked((int)saved.EditorRevision), Document = json.RootElement.Clone() };
    }

    public static PutItemRequest SeedRequest(Definition definition, string runway) => new() {
        TableName = "CRMEmailTemplate", Item = DbCRUD<CRMEmailTemplateDb>.ToStorageAttributes(Record(definition, runway)),
        ConditionExpression = "attribute_not_exists(EmailTemplateID) OR (OrganizationID = :master AND EditorSource = :source AND Runway = :runway AND EditorRevision < :version)",
        ExpressionAttributeValues = new() {
            [":master"] = new AttributeValue(AppConfigSettings.MASTER_ACCOUNT_ID), [":source"] = new AttributeValue("system-design"),
            [":runway"] = new AttributeValue(runway), [":version"] = new AttributeValue { N = definition.Version.ToString(System.Globalization.CultureInfo.InvariantCulture) }
        }
    };

    public static async Task<string> CreateCopyAsync(string organizationId, string sourceId, string name, ILambdaContext context)
    {
        if (string.IsNullOrWhiteSpace(organizationId) || organizationId == AppConfigSettings.MASTER_ACCOUNT_ID)
            throw new ArgumentException("An organization is required for a design copy.");
        var definition = await ReadAsync(sourceId, context);
        var document = Document(definition);
        await ApplyBrandingAsync(document, organizationId, context);
        var organization = await DbCRUD<OrganizationDb>.ReadConsistentAsync(organizationId, context);
        foreach (var block in EmailDocumentRenderer.AllBlocks(document))
        {
            block.Id = "block_" + Guid.NewGuid().ToString("N");
            if (block.CallToAction?.ActionUrl == "[LEARN_MORE_URL]" && Uri.TryCreate(organization?.WebsiteUrl, UriKind.Absolute, out var website) && website.Scheme == "https")
                block.CallToAction.ActionUrl = website.AbsoluteUri;
        }
        var copy = Record(definition, AWSBaseClass.GetAlias(context));
        copy.EmailTemplateID = FormatValue.NewID();
        copy.OrganizationID = organizationId;
        copy.Name = string.IsNullOrWhiteSpace(name) ? definition.Name + " (copy)" : name;
        if (copy.Name.Length > 200) throw new ArgumentException("The copy name is too long.");
        copy.TemplateKind = "composed";
        copy.InheritedTemplateID = sourceId;
        copy.InheritedTemplateVersion = definition.Version;
        copy.EditorSource = "design-copy";
        copy.EditorRevision = 1;
        // An unbound draft is editable, but the normal update/publish validation requires real resources.
        copy.EditorJson = JsonSerializer.Serialize(document, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await DbCRUD<CRMEmailTemplateDb>.CreateAsync(copy, context);
        return copy.EmailTemplateID;
    }

    public static async Task SeedAsync(ILambdaContext context, Func<CRMEmailTemplateDb, Task<bool>> insert = null, string runwayOverride = null)
    {
        string runway = runwayOverride ?? AWSBaseClass.GetAlias(context);
        if (runway is not ("dev" or "prod") || (runwayOverride == null && AWSBaseClass.GetFullAlias(context) is not ("gany_dev" or "gany_prod"))) throw new ArgumentException("An explicit GiveAnywhere environment alias is required.");
        if (insert != null) {
            foreach (var definition in Definitions) await insert(Record(definition, runway));
            return;
        }
        using var client = DbCRUD<CRMEmailTemplateDb>.DBClient(context);
        foreach (var definition in Definitions) {
            try { await client.PutItemAsync(SeedRequest(definition, runway)); }
            catch (ConditionalCheckFailedException) { /* Same/newer system versions and customer records are preserved. */ }
        }
    }

    /// <summary>Apply the existing organization theme once when creating a copy or preview. User overrides remain editable.</summary>
    public static async Task ApplyBrandingAsync(EmailDocument document, string organizationId, ILambdaContext context)
    {
        var personalization = await OrganizationOperation.GetPersonalizationAsync(organizationId, context);
        var tokens = personalization?.PersonalizationSettings?.SelectedTheme == null
            ? new Dictionary<string, object>()
            : await OrganizationOperation.AddBrandingTokensAsync(organizationId, new Dictionary<string, object>(), context);
        ApplyColors(document, tokens);
        var profile = await OrganizationOperation.GetProfileAsync(organizationId, context);
        var contact = new[] { profile?.Address, profile?.Email, profile?.Phone }.Where(value => !string.IsNullOrWhiteSpace(value));
        string details = string.Join("\n", contact);
        if (!string.IsNullOrWhiteSpace(details))
            foreach (var footer in EmailDocumentRenderer.AllBlocks(document).Where(block => block.Type == "footer"))
                footer.Text += "\n\n" + details;
    }

    public static void ApplyColors(EmailDocument document, Dictionary<string, object> tokens)
    {
        string Color(string key, string fallback) => tokens.TryGetValue(key, out var value) && Regex.IsMatch(value?.ToString() ?? "", "^#[0-9a-fA-F]{6}$") ? value.ToString() : fallback;
        string primary = Color("[PRIMARY_COLOR]", "#183C3B"), accent = Color("[ACCENT_COLOR]", "#EFF4F3");
        foreach (var block in EmailDocumentRenderer.AllBlocks(document))
        {
            if (block.Color == "#183C3B") block.Color = ContrastText(primary) == "#FFFFFF" ? primary : "#183C3B";
            if (block.Background == "#183C3B") { block.Background = primary; block.Color = ContrastText(primary); }
            if (block.Background == "#EFF4F3") { block.Background = accent; block.Color = ContrastText(accent); }
        }
    }
    private static string ContrastText(string color)
    {
        double Channel(int start) {
            double value = Convert.ToInt32(color.Substring(start, 2), 16) / 255d;
            return value <= .04045 ? value / 12.92 : Math.Pow((value + .055) / 1.055, 2.4);
        }
        double luminance = .2126 * Channel(1) + .7152 * Channel(3) + .0722 * Channel(5);
        return luminance > .179 ? "#000000" : "#FFFFFF";
    }

}
