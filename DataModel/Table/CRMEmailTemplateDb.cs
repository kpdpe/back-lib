using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("CRMEmailTemplate")]
    public class CRMEmailTemplateDb
    {
        public string PreviewText { get; set; } = "";
        [PrimaryKey]
        public string EmailTemplateID { get; set; } = DefaultValue.EMPTY_STRING;

        // Operations removal retains the document, immutable versions and delivery history.
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string DeletedBy { get; set; } = "";


        // id of the organization 
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ImportSource { get; set; } = "";
        public string ImportSnapshotKey { get; set; } = "";
        public string HtmlDocumentKey { get; set; } = "";
        public string AssetManifestJson { get; set; } = "";

        public string TemplateKind { get; set; } = "";

        public string DesignStyle { get; set; } = "";

        public string InheritedTemplateID { get; set; } = "";

        public long InheritedTemplateVersion { get; set; } = 0;
        public string EditorJson { get; set; } = null;

        public int EditorSchemaVersion { get; set; } = 0;

        public long EditorRevision { get; set; } = 0;

        public string PlainText { get; set; } = "";

        public string EditorStatus { get; set; } = "";

        public string EditorCategory { get; set; } = "general-outreach";

        public string EditorSource { get; set; } = "manual";

        public long EditorPublishedVersion { get; set; } = 0;

        public string EditorPublishedID { get; set; } = "";

        public string EditorParentID { get; set; } = "";

        // name of the template
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // subject
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        // message content
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        // Reference only; newsletter HTML remains in Resource Center S3 storage.
        public string ResourceID { get; set; } = DefaultValue.EMPTY_STRING;

        // description
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // tokens - comma separated
        public string Tokens { get; set; } = DefaultValue.EMPTY_STRING;

        // email type
        public string EmailType { get; set; } = Model.EmailType.TypeToString(Model.EmailType.Type.Trigger);

        // template type
        public string TemplateType { get; set; } = EmailTemplateType.TypeToString(EmailTemplateType.Type.Default);

        // template type = flyer -> document_id (pdf)
        public string TemplateTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // template type = flyer -> image url
        public string FlyerImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string TriggerType { get; set; } = CRMTriggerType.TypeToString(CRMTriggerType.Type.NA);

        public string SelectionCriteria { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        public CallToActionSection? ActionSection { get; set; } = null;

        public string EventType { get; set; } = DefaultValue.EMPTY_STRING;

        public string Hints { get; set; } = DefaultValue.EMPTY_STRING;

        public bool Sendable { get; set; } = true;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public bool HideTopBanner { get; set; } = false;
    }
}
