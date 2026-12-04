using Amazon.S3;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TriggerPayload
    {
        [JsonProperty("oragnization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class CampaignPayload: TriggerPayload
    {
        //!TODO: add additional data fields as needed
        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("start_date")]
        public DateTime? StartDate { get; set; } = null;

        [JsonProperty("account_type")]
        public DateTime? EndDate { get; set; } = null;
    }

    public class EventPayload : TriggerPayload
    {
        //!TODO: add additional data fields as needed
        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_type")]
        public string EventType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("start_date")]
        public DateTime? StartDate { get; set; } = null;

        [JsonProperty("account_type")]
        public DateTime? EndDate { get; set; } = null;
    }

    public class StorePayload : TriggerPayload
    {
        //!TODO: add additional data fields as needed
        [JsonProperty("store_id")]
        public string StoreID { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class ClassPayload : TriggerPayload
    {
        //!TODO: add additional data fields as needed
        [JsonProperty("class_id")]
        public string ClassID { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class AccountPayload : TriggerPayload
    {
        //!TODO: add additional data fields as needed
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class RecurringCreatedPayload : TriggerPayload
    {
        //!TODO: add additional data fields as needed
        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class SponsorshipCreatedPayload : TriggerPayload
    {
        //!TODO: add additional data fields as needed
        [JsonProperty("sponsor_account_id")]
        public string SponsorAccountID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
