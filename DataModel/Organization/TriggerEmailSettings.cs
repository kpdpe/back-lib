using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TriggerEmailSettings
    {
        [JsonProperty("template_overrides")] public Dictionary<string, string> TemplateOverrides { get; set; } = new();

        [JsonProperty("open_raffle")]
        public bool OpenRaffle { get; set; } = false;

        [JsonProperty("close_raffle")]
        public bool CloseRaffle { get; set; } = false;

        [JsonProperty("open_store")]
        public bool OpenStore { get; set; } = false;

        [JsonProperty("close_store")]
        public bool CloseStore { get; set; } = false;

        [JsonProperty("open_auction")]
        public bool OpenAuction { get; set; } = false;

        [JsonProperty("close_auction")]
        public bool CloseAuction { get; set; } = false;

        [JsonProperty("open_event")]
        public bool OpenEvent { get; set; } = false;

        [JsonProperty("close_event")]
        public bool CloseEvent { get; set; } = false;

        [JsonProperty("open_campaign")]
        public bool OpenCampaign { get; set; } = false;

        [JsonProperty("close_campaign")]
        public bool CloseCampaign { get; set; } = false;

        [JsonProperty("open_account")]
        public bool OpenAccount { get; set; } = false;

        [JsonProperty("close_account")]
        public bool CloseAccount { get; set; } = false;

        [JsonProperty("anniversary")]
        public bool Anniversary { get; set; } = false;

        [JsonProperty("pledge_lapsed")]
        public bool LapsedPledge { get; set; } = false;

        [JsonProperty("pledge_lapsed_urgent")]
        public bool LapsedPledgeUrgent { get; set; } = false;

        [JsonProperty("holiday_greeting")]
        public bool Holiday{ get; set; } = false;

        [JsonProperty("past_due_pledge")]
        public bool PastDuePledge{ get; set; } = false;

        [JsonProperty("pledge_reminder")]
        public bool PledgeReminder { get; set; } = false;

        [JsonProperty("new_year")]
        public bool NewYear { get; set; } = false;

        [JsonProperty("birthday")]
        public bool Birthday { get; set; } = false;

        [JsonProperty("donation_lapsed")]
        public bool LapsedDonor { get; set; } = false;

        [JsonProperty("renewal_recurring")]
        public bool RenewalRecurring { get; set; } = false;

        [JsonProperty("large_donation")]
        public bool LargeDonation { get; set; } = false;

        [JsonProperty("recurring_renewal")]
        public bool RecurringCreated { get; set; } = false;

        [JsonProperty("sponsorship_created")]
        public bool SponsorshipCreated { get; set; } = false;

        [JsonProperty("sender_email_address_id")]
        public string SenderEmailAddressID{ get; set; } = DefaultValue.EMPTY_STRING;

    }
}
