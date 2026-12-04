using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Team
    {
        [JsonProperty("team_id")]
        public string TeamID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // associated campaign ID
        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_name")]
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the captain or team leader
        [JsonProperty("captain_name")]
        public string CaptainName { get; set; } = DefaultValue.EMPTY_STRING;

        // individual account id / email of the captain
        [JsonProperty("captain_account_id")]
        public string CaptainAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("captain_email")]
        public string CaptainEmail { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the attribute: t-shirt size, hat size, etc.
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // detail description if provided
        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        // tagline
        [JsonProperty("tagline")]
        public string Tagline { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        // last updated
        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DateTime.MinValue;

        // short code for the team's URL
        [JsonProperty("short_code")]
        public string ShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        // unique code for the team
        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        // goal amount for the team
        [JsonProperty("goal_amount")]
        public decimal GoalAmount { get; set; } = 0;

        [JsonProperty("has_target_goal")]
        public bool HasTargetGoal { get; set; } = false;

        // environment runway
        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // qrcode_url
        [JsonProperty("qrcode_url")]
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // qrcode_url
        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        // collection result
        [JsonProperty("collection_result")]
        public CollectionResult CollectionResult { get; set; } = new CollectionResult();

        [JsonProperty("call_to_action_buttons")]
        public CallToActionButtons CallToActionButtons { get; set; } = new CallToActionButtons() { GiveNow = true, PledgeFutureDonation = false, RecurringDonation = false, Sponsor = false };

        [JsonProperty("sponsor_account_id")]
        public string SponsorAccountID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
