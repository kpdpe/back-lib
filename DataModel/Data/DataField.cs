using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DataFieldListItem
    {
        // The actual text of the list item (e.g., "Pickup Option A")
        [JsonProperty("list_item_text")]
        public string ListItemText { get; set; } = DefaultValue.EMPTY_STRING;

        // The unique additional data for THIS specific item (e.g., "Requires signature")
        [JsonProperty("data_ext")]
        public string DataExt { get; set; } = DefaultValue.EMPTY_STRING;

        // what is the type of the extra data (e.g., "Instruction")
        [JsonProperty("data_ext_type")]
        public string DataExtType { get; set; } = DefaultValue.EMPTY_STRING;

        // Unique identifier for the list item
        [JsonProperty("list_item_id")]
        public string ListItemID { get; set; } = DefaultValue.EMPTY_STRING;
    }


    public class DataField
    {
        [JsonProperty("intake_condition")] public CampaignQuestionCondition IntakeCondition { get; set; }
        [JsonProperty("enabled")]
        public bool Enabled { get; set; } = true;

        [JsonProperty("help_text")]
        public string HelpText { get; set; } = "";

        [JsonProperty("placeholder")]
        public string Placeholder { get; set; } = "";

        // Required acknowledgments must be checked; ordinary Boolean questions accept either answer.
        [JsonProperty("require_true")]
        public bool RequireTrue { get; set; } = false;

        public static readonly string PID_PICKUP_REQUIRE = "9f538159-320e-4344-a858-04ff3c29157a";
#if false
        public static readonly string PID_PICKUP_TIME = "a233d086-21c3-4b8c-9c52-6187325261bb";
        public static readonly string PID_PICKUP_LOCATION = "a7806477-ac44-4b0a-bce4-4d84a56c6e30";
#endif
        public static readonly string PID_PICKUP_CONTACT_PERSON = "c6cb52a1-5d10-4a43-87cf-fe2609dc867f";
        public static readonly string PID_PICKUP_CONTACT_EMAIL = "2ff0c010-34db-4f95-9df2-49b1a8cfd0df";
        public static readonly string PID_PICKUP_CONTACT_PHONE = "3fd78851-64ca-46dd-b6e0-f97d44ae54b8";

        public static readonly string REGEX_EMAIL = "^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$";
        public static readonly string REGEX_PHONE = "^(?:\\+?1[-.\\s]?)?(?:\\(?([2-9]\\d{2})\\)?[-.\\s]?)([2-9]\\d{2})[-.\\s]?(\\d{4})(?:\\s*(?:x|ext\\.?|extension)\\s*(\\d{1,6}))?$";

        [JsonProperty("datafield_id")]
        public string DataFieldID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("label")]
        public string Label { get; set; } = DefaultValue.EMPTY_STRING;

        // One of: Text | Date | Bool | Phone | Email | Numeric
        [JsonProperty("type")]
        public string Type { get; set; } = DataFieldType.TypeToString(DataFieldType.Type.Text);

        // Whether a value is required at submission time
        [JsonProperty("required")]
        public bool Required { get; set; } = false;

        // Optional constraints (use what you need)
        [JsonProperty("min_len")]
        public int? MinLen { get; set; } = null;

        [JsonProperty("max_len")]
        public int? MaxLen { get; set; } = null;

        [JsonProperty("default_text")]
        public string DefaultText { get; set; } = DefaultValue.EMPTY_STRING;


        [JsonProperty("reg_ex")]
        public string Regex { get; set; } = DefaultValue.EMPTY_STRING;          // for custom text patterns

        [JsonProperty("min_date")]
        public DateTime? MinDate { get; set; } = null;

        [JsonProperty("max_date")]
        public DateTime? MaxDate { get; set; } = null;

        [JsonProperty("default_date")]
        public DateTime? DefaultDate { get; set; } = null;

        // event, class,..etc
        [JsonProperty("source")]
        public string Source { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_id")]
        public string SourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("privacy_state")]
        public string PrivacyState { get; set; } = PrivacyAttribute.AttributeToString(PrivacyAttribute.Attribute.Public);

        [JsonProperty("private_id")]
        public string PrivateID { get; set; } = DefaultValue.EMPTY_STRING;

        // use this field to store extra data if needed. i.e. promo code, referral code, ..etc
        [JsonProperty("data_ext")]
        public string DataExt { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("data_ext_type")]
        public string DataExtType { get; set; } = DefaultValue.EMPTY_STRING;

        // list item text -- set when type is List
        [JsonProperty("list_items")]
        public List<DataFieldListItem> ListItems { get; set; } = new List<DataFieldListItem>();

        [JsonProperty("min_timeofday")]
        public DateTime? MinTimeOfDay { get; set; } = null;

        [JsonProperty("max_timeofday")]
        public DateTime? MaxTimeOfDay { get; set; } = null;

        [JsonProperty("default_timeofday")]
        public DateTime? DefaultTimeOfDay { get; set; } = null;

        [JsonProperty("min_number")]
        public int? MinNumber { get; set; } = null;

        [JsonProperty("max_number")]
        public int? MaxNumber { get; set; } = null;

        [JsonProperty("default_number")]
        public int? DefaultNumber { get; set; } = null;

        [JsonProperty("display_order")]
        public int DisplayOrder { get; set; } = int.MaxValue;
    }

    public class DataFieldItem
    {
        [JsonProperty("datafield_id")]
        public string DataFieldID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("private_id")]
        public string PrivateID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("label")]
        public string Label { get; set; } = DefaultValue.EMPTY_STRING;

        // One of: Text | Date | Bool | Phone | Email | Numeric
        [JsonProperty("type")]
        public string Type { get; set; } = DataFieldType.TypeToString(DataFieldType.Type.Text);

        // Whether a value is required at submission time
        [JsonProperty("required")]
        public bool Required { get; set; } = false;

        // Whether a value is required at submission time
        [JsonProperty("item_data")]
        public string Data { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("item_data_ext")]
        public string DataExt { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("item_data_exttype")]
        public string DataExtType { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
