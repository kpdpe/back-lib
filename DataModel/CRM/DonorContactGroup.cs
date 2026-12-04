using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DonorContactGroup
    {
        // Response-only snapshot. Null means membership cannot currently be evaluated.
        [JsonProperty("outreach_summary", NullValueHandling = NullValueHandling.Include)]
        public DonorContactGroupSummary? OutreachSummary { get; set; }

        [JsonProperty("contact_group_id")]
        public string DonorContactGroupID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime? CreateDate { get; set; } = null;

        [JsonProperty("last_update")]
        public DateTime? LastUpdateDate { get; set; } = null;

        [JsonProperty("group_type")]
        public string GroupType { get; set; } = DonorGroupType.TypeToString(DonorGroupType.Type.Managed);

        [JsonProperty("selection_criteria")]
        public string SelectionCriteria { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("privacy_state")]
        public string PrivacyState { get; set; } = PrivacyAttribute.AttributeToString(PrivacyAttribute.Attribute.Private);
    }
}
