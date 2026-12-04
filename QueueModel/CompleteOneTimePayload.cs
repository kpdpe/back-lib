using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public class CompleteOneTimePayloadData
    {
        [JsonProperty("transaction_details")]
        public TransactionDetails Details { get; set; } = null;

        [JsonProperty("qrcode_type")]
        public string QRCodeType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode_type_id")]
        public string QRCodeTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sponsor_username")]
        public string SponsorUsername { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("recurring_frequency")]
        public string RecurringFrequency { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("key_values")]
        public List<KeyValuePair<string, string>> KeyValues { get; set; } = new List<KeyValuePair<string, string>>();

        [JsonProperty("create_account")]
        public bool CreateAccount { get; set; } = false;

        [JsonProperty("email_optin")]
        public bool EmailOptin { get; set; } = true;

        [JsonProperty("sms_optin")]
        public bool SMSOptin { get; set; } = true;

        [JsonProperty("payment_info_json")]
        public string PaymentInfoJson { get; set; } = null;

        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_type")]
        public string PaymentSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("schedule_type")]
        public string ScheduleType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("target_source_id")]
        public string TargetSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("target_source_type")]
        public string TargetSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("action_id")]
        public string ActionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_id")]
        public string EmailID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_method")]
        public string PaymentMethod { get; set; } = PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard);

        [JsonProperty("recurring_giving")]
        public bool RecurringGiving { get; set; } = false;

        [JsonProperty("meta_data")]
        public Dictionary<string, string> MetaData { get; set; } = new Dictionary<string, string>();
    }
}
