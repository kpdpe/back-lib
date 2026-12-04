using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DonorPledge
    {
        [Newtonsoft.Json.JsonProperty("social_post_id")]
        public string SocialPostID { get; set; } = "";
        [Newtonsoft.Json.JsonProperty("sms_message_id")]
        public string SmsMessageID { get; set; } = "";


        [JsonProperty("donor_pledge_id")]
        public string DonorPledgeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization")]
        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("donor_contact_id")]
        public string DonorContactID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign")]
        public string Campaign { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("pledge_amount")]
        public decimal PledgeAmount { get; set; } = 0;

        [JsonProperty("donation_amount")]
        public decimal DonationAmount { get; set; } = 0;

        [JsonProperty("balance_amount")]
        public decimal BalanceAmount { get; set; } = 0;

        [JsonProperty("due_date")]
        public DateTime? DueDate { get; set; } = null;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("payment_source_type")]
        public string PaymentSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_name")]
        public string PaymentSourceName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_link")]
        public bool EmailLink { get; set; } = false;
    }
}
