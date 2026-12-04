using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SubscriptionActivity
    {
        [JsonProperty("activity_id")]
        public string ActivityID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("subscription")]
        public string Subscription { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("frequency")]
        public string Frequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly);

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("last_updated")]
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("year_month")]
        public string YearMonth { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


        [JsonProperty("members_count")]
        public long StaffMembersCount { get; set; } = 0;

        [JsonProperty("members_added")]
        public long StaffMembersAdded { get; set; } = 0;

        [JsonProperty("members_removed")]
        public long StaffMembersRemoved { get; set; } = 0;
        

        [JsonProperty("campaigns_created")]
        public long CampaignsCreated { get; set; } = 0;

        [JsonProperty("campaigns_opened")]
        public long CampaignsOpened { get; set; } = 0;

        [JsonProperty("campaigns_closed")]
        public long CampaignsClosed { get; set; } = 0;


        [JsonProperty("stores_created")]
        public long StoresCreated { get; set; } = 0;

        [JsonProperty("stores_opened")]
        public long StoresOpened { get; set; } = 0;

        [JsonProperty("stores_closed")]
        public long StoresClosed { get; set; } = 0;

        [JsonProperty("stores_remaining")]
        public long StoresRemaining { get; set; } = 0;

        [JsonProperty("addon_stores_purchased")]
        public long AddOnStoresPurchased { get; set; } = 0;

        [JsonProperty("addon_stores_claimed")]
        public long AddOnStoresClaimed { get; set; } = 0;



        [JsonProperty("events_created")]
        public long TicketEventsCreated { get; set; } = 0;

        [JsonProperty("events_opened")]
        public long TicketEventsOpened { get; set; } = 0;

        [JsonProperty("events_closed")]
        public long TicketEventsClosed { get; set; } = 0;

        [JsonProperty("events_remaining")]
        public long TicketEventsRemaining { get; set; } = 0;

        [JsonProperty("addon_events_purchased")]
        public long AddOnTicketEventsPurchased { get; set; } = 0;

        [JsonProperty("addon_events_claimed")]
        public long AddOnTicketEventsClaimed { get; set; } = 0;


        [JsonProperty("classes_created")]
        public long ClassesCreated { get; set; } = 0;

        [JsonProperty("classes_opened")]
        public long ClassesOpened { get; set; } = 0;

        [JsonProperty("classes_closed")]
        public long ClassesClosed { get; set; } = 0;

        [JsonProperty("classes_remaining")]
        public long ClassesRemaining { get; set; } = 0;

        [JsonProperty("addon_classes_purchased")]
        public long AddOnClassesPurchased { get; set; } = 0;

        [JsonProperty("addon_classes_claimed")]
        public long AddOnClassesClaimed { get; set; } = 0;


        [JsonProperty("auctions_created")]
        public long AuctionsCreated { get; set; } = 0;

        [JsonProperty("auctions_opened")]
        public long AuctionsOpened { get; set; } = 0;

        [JsonProperty("auctions_closed")]
        public long AuctionsClosed { get; set; } = 0;

        [JsonProperty("auctions_remaining")]
        public long AuctionsRemaining { get; set; } = 0;

        [JsonProperty("addon_auctions_purchased")]
        public long AddOnAuctionsPurchased { get; set; } = 0;

        [JsonProperty("addon_auctions_claimed")]
        public long AddOnAuctionsClaimed { get; set; } = 0;


        [JsonProperty("raffles_created")]
        public long RafflesCreated { get; set; } = 0;

        [JsonProperty("raffles_opened")]
        public long RafflesOpened { get; set; } = 0;

        [JsonProperty("raffles_closed")]
        public long RafflesClosed { get; set; } = 0;

        [JsonProperty("raffles_remaining")]
        public long RafflesRemaining { get; set; } = 0;

        [JsonProperty("addon_raffles_purchased")]
        public long AddOnRafflesPurchased { get; set; } = 0;

        [JsonProperty("addon_raffles_claimed")]
        public long AddOnRafflesClaimed { get; set; } = 0;


        [JsonProperty("contacts_count")]
        public long ContactsCount { get; set; } = 0;

        [JsonProperty("contacts_added")]
        public long ContactsAdded { get; set; } = 0;

        [JsonProperty("contacts_removed")]
        public long ContactsRemoved { get; set; } = 0;

        [JsonProperty("contacts_remaining")]
        public long ContactsRemaining { get; set; } = 0;

        [JsonProperty("addon_contacts_purchased")]
        public long AddOnContactsPurchased { get; set; } = 0;

        [JsonProperty("addon_contacts_claimed")]
        public long AddOnContactsClaimed { get; set; } = 0;


        [JsonProperty("email_count")]
        public long EmailCount { get; set; } = 0;

        [JsonProperty("emails_sent")]
        public long MonthlyEmailsSent { get; set; } = 0;

        [JsonProperty("email_overage")]
        public long MonthlyEmailOverage { get; set; } = 0;

        [JsonProperty("email_remaining")]
        public long MonthlyEmailRemaining { get; set; } = 0;

        // Additional add on monthly emails 
        [JsonProperty("addon_email_purchased")]
        public long AddOnMonthlyEmailsPurchased { get; set; } = 0;

        // this is tracks paid priority support
        [JsonProperty("addon_priority_support")]
        public bool AddOnMonthlyPrioritySupport { get; set; } = false;


        // this is tracks paid AI capabilitiesMon
        [JsonProperty("addon_ai_capabilities")]
        public bool AddOnMonthlyAICapabilities { get; set; } = false;

        // this is tracks paid Offline BI capabilities
        [JsonProperty("addon_bi_capabilities")]
        public bool AddOnMonthlyBICapabilities { get; set; } = false;


        // this is tracks paid branding
        [JsonProperty("addon_branding")]
        public bool AddOnMonthlyBranding { get; set; } = false;

        [JsonProperty("sms_credits_used")]
        public long MonthlySMSCreditsUsed { get; set; } = 0;

        [JsonProperty("sms_credits_remaining")]
        public long MonthlySMSCreditsRemaining { get; set; } = 0;

        [JsonProperty("addon_sms_credits_purchased")]
        public long AddOnMonthlySMSCreditsPurchased { get; set; } = 0;

    }
}
