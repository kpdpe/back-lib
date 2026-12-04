using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model
{
    public class CreateEmailTemplateHtmlRequest : LambdaRequest
    {
        [JsonProperty("import")]
        public EmailImportCommand Import { get; set; }

        [JsonProperty("design_preview_id")]
        public string DesignPreviewId { get; set; } = "";
        [JsonProperty("editor_json")]
        public string EditorJson { get; set; } = null;

        // id of the nonprofit
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("hide_top_banner")]
        public bool HideTopBanner { get; set; } = false;

        [JsonProperty("action_section")]
        public CallToActionSection ActionSection { get; set; } = null;
    }
}
