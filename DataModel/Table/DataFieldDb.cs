using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("DataField")]
    public class DataFieldDb
    {
        public CampaignQuestionCondition IntakeCondition { get; set; }
        public bool Enabled { get; set; } = true;

        public string HelpText { get; set; } = "";

        public string Placeholder { get; set; } = "";

        // Required acknowledgments must be checked; ordinary Boolean questions accept either answer.
        public bool RequireTrue { get; set; } = false;

        [PrimaryKey]
        public string DataFieldID { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last update
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // label shown to user
        public string Label { get; set; } = DefaultValue.EMPTY_STRING;

        // One of: Text | Date | Bool | Phone | Email | Numeric
        public string Type { get; set; } = DataFieldType.TypeToString(DataFieldType.Type.Text);

        // list items
        public List<DataFieldListItem> ListItems { get; set; } = new List<DataFieldListItem>();

        // Whether a value is required at submission time
        public bool Required { get; set; } = false;

        // enforce minimum length of text
        public int? MinLen { get; set; } = null;

        // Optional constraints (use what you need)
        public int? MaxLen { get; set; } = null;

        // default - text value
        public string DefaultText { get; set; } = DefaultValue.EMPTY_STRING;

        // treeg ex for email and phone validation
        public string Regex { get; set; } = DefaultValue.EMPTY_STRING;

        // enforce min date for date type
        public DateTime? MinDate { get; set; } = null;

        // enforce max date for date type
        public DateTime? MaxDate { get; set; } = null;

        // default for date
        public DateTime? DefaultDate { get; set; } = null;

        // enforce min time of day for time type
        public DateTime? MinTimeOfDay { get; set; } = null;

        // enforce max time of day for time type
        public DateTime? MaxTimeOfDay { get; set; } = null;

        // default for time of day for time type
        public DateTime? DefaultTimeOfDay { get; set; } = null;

        // event, class,..etc
        public string Source { get; set; } = DefaultValue.EMPTY_STRING;

        // event id, class id, etc
        public string SourceID { get; set; } = DefaultValue.EMPTY_STRING;

        // public=collect from donor, private = internal use only
        public string PrivacyState { get; set; } = PrivacyAttribute.AttributeToString(PrivacyAttribute.Attribute.Public);

        // private id 
        public string PrivateID { get; set; } = DefaultValue.EMPTY_STRING;

        // use this field to store extra data if needed. i.e. promo code, referral code, ..etc
        public string DataExt { get; set; } = DefaultValue.EMPTY_STRING;

        // what is the data type of DataExt
        public string DataExtType { get; set; } = DataFieldType.TypeToString(DataFieldType.Type.Text);

        // enforce minimum number
        public int? MinNumber { get; set; } = null;

        // enforce maximum number
        public int? MaxNumber { get; set; } = null;

        // support for default number
        public int? DefaultNumber { get; set; } = null;

        // display order
        public int DisplayOrder { get; set; } = int.MaxValue;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
