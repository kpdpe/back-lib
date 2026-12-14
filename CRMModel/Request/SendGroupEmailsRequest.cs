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
    public class SendGroupEmailsRequest : LambdaRequest
    {
        [JsonProperty("compose")] public Newtonsoft.Json.Linq.JObject Compose { get; set; }

        [JsonProperty("idempotency_key")] public string IdempotencyKey { get; set; } = "";
        [JsonProperty("sent_email_id")] public string SentEmailID { get; set; } = "";

        // which account
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // id of the email template in CRMEmailTemplate
        // which account
        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // need ID as we will need to grab a signature for the from address
        [JsonProperty("email_address_id")]
        public string FromEmailAddressID { get; set; } = DefaultValue.EMPTY_STRING;

        // id of the email template in CRMEmailTemplate
        [JsonProperty("email_template_id")]
        public string TemplateID { get; set; } = DefaultValue.EMPTY_STRING;

        // contact group id -- could be null if it's from tragger condition. if group_id == organization_id => all contacts in the organization.   
        [JsonProperty("group_ids")]
        public List<string> GroupIDs { get; set; } = new List<string>();

        // contact group type: all, mananged, or    
        [JsonProperty("group_type")]
        public string GroupType { get; set; } = DonorGroupType.TypeToString(DonorGroupType.Type.Managed);

        // group of 1 -- updated requirements calls for reaching out to a single contact
        [JsonProperty("contact_id")]
        public string ContactID { get; set; } = DefaultValue.EMPTY_STRING;

        // type
        [JsonProperty("email_type")]
        public string Type { get; set; } = EmailType.TypeToString(EmailType.Type.AdHoc);

        // adhoc = "", schedule/trigger=schedule_id
        [JsonProperty("email_type_id")]
        public string TypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // trigger type
        [JsonProperty("trigger_type")]
        public string TriggerType { get; set; } = CRMTriggerType.TypeToString(CRMTriggerType.Type.NA);

        [JsonProperty("event_type")]
        public string EventType { get; set; } = DataModel.Model.EventType.TypeToString(DataModel.Model.EventType.Type.NA);

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
