using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CRMEmailTemplate
    {
        [JsonProperty("preview_text")] public string PreviewText { get; set; } = "";

        [JsonIgnore]
        public bool OperatorSharedTemplateEdit { get; set; }
        [JsonProperty("email_template_id")]
        public string EmailTemplateID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("import_source")] public string ImportSource { get; set; } = "";
        [JsonProperty("import_snapshot_key")] public string ImportSnapshotKey { get; set; } = "";
        [JsonProperty("html_document_key")] public string HtmlDocumentKey { get; set; } = "";
        [JsonProperty("asset_manifest_json")] public string AssetManifestJson { get; set; } = "";
        [JsonProperty("import_session_id")] public string ImportSessionId { get; set; } = "";

        [JsonProperty("template_kind")]
        public string TemplateKind { get; set; } = "";

        [JsonProperty("design_style")]
        public string DesignStyle { get; set; } = "";

        [JsonProperty("inherited_template_id")]
        public string InheritedTemplateID { get; set; } = "";

        [JsonProperty("inherited_template_version")]
        public long InheritedTemplateVersion { get; set; } = 0;
        [JsonProperty("template_scope")]
        public string TemplateScope => OrganizationID == AppConfigSettings.MASTER_ACCOUNT_ID ? "platform" : "organization";

        [JsonProperty("converted_from_id")]
        public string ConvertedFromID { get; set; } = "";

        [JsonProperty("editor_json")]
        public string EditorJson { get; set; } = null;

        [JsonProperty("editor_schema_version")]
        public int EditorSchemaVersion { get; set; } = 0;

        [JsonProperty("editor_revision")]
        public long EditorRevision { get; set; } = 0;

        [JsonProperty("plain_text")]
        public string PlainText { get; set; } = "";

        [JsonProperty("editor_status")]
        public string EditorStatus { get; set; } = "";

        [JsonProperty("editor_category")]
        public string EditorCategory { get; set; } = "general-outreach";

        [JsonProperty("editor_source")]
        public string EditorSource { get; set; } = "manual";

        [JsonProperty("editor_published_version")]
        public long EditorPublishedVersion { get; set; } = 0;

        [JsonProperty("editor_published_id")]
        public string EditorPublishedID { get; set; } = "";

        [JsonProperty("editor_parent_id")]
        public string EditorParentID { get; set; } = "";

        [JsonProperty("editor_operation")]
        public string EditorOperation { get; set; } = "";
        [JsonProperty("editor_restore_version")]
        public long EditorRestoreVersion { get; set; }

        [JsonProperty("duplicate_from_id")]
        public string DuplicateFromID { get; set; } = "";

        // name of the template
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // subject
        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        // message content
        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        // Null means preserve on update; an empty string explicitly unlinks.
        [JsonProperty("resource_id")]
        public string? ResourceID { get; set; } = null;

        // Omitted by older clients: preserve the saved preference on update.
        [JsonProperty("hide_top_banner")]
        public bool? HideTopBanner { get; set; } = null;

        // description
        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // hints
        [JsonProperty("hints")]
        public string Hints { get; set; } = DefaultValue.EMPTY_STRING;

        // type
        [JsonProperty("email_type")]
        public string EmailType { get; set; } = Model.EmailType.TypeToString(Model.EmailType.Type.Schedule);

        [JsonProperty("template_type")]
        public string TemplateType { get; set; } = EmailTemplateType.TypeToString(EmailTemplateType.Type.Default);

        // template type = flyer -> document_id (pdf)
        [JsonProperty("template_type_id")]
        public string TemplateTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // flyer image
        [JsonProperty("flyer_image")]
        public string FlyerImage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("flyer_image_url")]
        public string FlyerImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("trigger_type")]
        public string TriggerType { get; set; } = CRMTriggerType.TypeToString(CRMTriggerType.Type.NA);

        [JsonProperty("selection_criteria")]
        public string SelectionCriteria { get; set; } = DefaultValue.EMPTY_STRING;

        // tokens - comma separated
        [JsonProperty("tokens")]
        public string Tokens { get; set; } = DefaultValue.EMPTY_STRING;

        // call to actions
        [JsonProperty("action_section")]
        public CallToActionSection? ActionSection{ get; set; } = null;

        [JsonProperty("last_update")]
        public DateTime LastUpdate{ get; set; } = DateTime.UtcNow;

        [JsonProperty("event_type")]
        public string EventType { get; set; } = DefaultValue.EMPTY_STRING;

        // sendable - defaullt is true
        [JsonProperty("sendable")]
        public bool Sendable { get; set; } = true;

    }
}
