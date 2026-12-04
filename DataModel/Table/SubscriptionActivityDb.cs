using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    // this table provides monthly subscription information 
    [Alias("SubscriptionActivity")]
    public class SubscriptionActivityDb
    {
        [PrimaryKey]
        public string SubscriptionActivityID { get; set; } = DefaultValue.EMPTY_STRING;

        // account id
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // subscription
        public string Subscription { get; set; } = DefaultValue.EMPTY_STRING;

        // subscription frequency
        public string Frequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly);

        // date created 
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // date last updated
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // year-month - support monthly usage
        public string YearMonth { get; set; } = DefaultValue.EMPTY_STRING;

        // environment
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


        
        // staff members count
        public long StaffMembersCount { get; set; } = 0;
        
        public long StaffMembersAdded { get; set; } = 0;
        
        public long StaffMembersRemoved { get; set; } = 0;

        
        
        // campaigns created count -- since start of the subscription
        public long CampaignsCreated { get; set; } = 0;

        // campaigns open -- this month
        public long CampaignsOpened { get; set; } = 0;

        // campaigns closed -- this month
        public long CampaignsClosed { get; set; } = 0;

        
        
        // stores created count -- since start of the subscription
        public long StoresCreated { get; set; } = 0;

        // campaigns open -- this month
        public long StoresOpened { get; set; } = 0;

        // campaigns closed -- this month
        public long StoresClosed { get; set; } = 0;

        // store remaining = (StoreAllowance + AddOnStoreAllowance) - StoresCreated
        public long StoresRemaining { get; set; } = 0;

        // this is tracks event/ticket purchased through addons
        public long AddOnStoresPurchased { get; set; } = 0;

        // this is tracks event/ticket purchased through addons
        public long AddOnStoresClaimed { get; set; } = 0;



        // ticket event created count -- since start of the subscription
        public long TicketEventsCreated { get; set; } = 0;

        // ticket event open -- this month
        public long TicketEventsOpened { get; set; } = 0;

        // ticket event closed -- this month
        public long TicketEventsClosed { get; set; } = 0;

        // store remaining = (TicketAllowance + AddOnTicketAllowance) - TicketEventsCreated
        public long TicketEventsRemaining { get; set; } = 0;

        // this is tracks event/ticket purchased through addons
        public long AddOnTicketEventsPurchased { get; set; } = 0;

        // this is tracks event/ticket purchased through addons
        public long AddOnTicketEventsClaimed { get; set; } = 0;


        // auctions created count -- since start of the subscription
        public long AuctionsCreated { get; set; } = 0;

        // auctions event open -- this month
        public long AuctionsOpened { get; set; } = 0;

        // auctions event closed -- this month
        public long AuctionsClosed { get; set; } = 0;

        // auction remaining = (AuctionAllowance + AddOnAuctionAllowance) - AuctionsCreated
        public long AuctionsRemaining { get; set; } = 0;

        // this is tracks raffle purchased through addons
        public long AddOnAuctionsPurchased { get; set; } = 0;

        // this is tracks raffle purchased through addons
        public long AddOnAuctionsClaimed { get; set; } = 0;


        // raffles created count -- since start of the subscription
        public long RafflesCreated { get; set; } = 0;

        // raffles open -- this month
        public long RafflesOpened { get; set; } = 0;

        // raffles closed -- this month
        public long RafflesClosed { get; set; } = 0;

        // raffles remaining = (RaffleAllowance + AddOnRaffleAllowance) - RafflesCreated
        public long RafflesRemaining { get; set; } = 0;

        // this is tracks raffle purchased through addons
        public long AddOnRafflesPurchased { get; set; } = 0;

        // this is tracks raffle purchased through addons
        public long AddOnRafflesClaimed { get; set; } = 0;


        // classes created count -- since start of the subscription
        public long ClassesCreated { get; set; } = 0;

        // classes open -- this month
        public long ClassesOpened { get; set; } = 0;

        // classes closed -- this month
        public long ClassesClosed { get; set; } = 0;

        // classes remaining = (ClassAllowance + AddOnClassAllowance) - ClassesCreated
        public long ClassesRemaining { get; set; } = 0;

        // this is tracks class purchased through addons
        public long AddOnClassesPurchased { get; set; } = 0;

        // this is tracks class purchased through addons
        public long AddOnClassesClaimed { get; set; } = 0;


        // contacts count -- since start of the subscription
        public long ContactsCount { get; set; } = 0;

        // contacts open -- this month
        public long ContactsAdded { get; set; } = 0;

        // contacts closed -- this month
        public long ContactsRemoved { get; set; } = 0;

        // contacts remaining = (ContactAllowance + AddOnContactAllowance) - ContactsCreated
        public long ContactsRemaining { get; set; } = 0;

        // additional allowable contacts from AddOns -- updated upon successful purchase
        public long AddOnContactsPurchased { get; set; } = 0;

        // additional allowable contacts from AddOns -- updated upon successful purchase
        public long AddOnContactsClaimed { get; set; } = 0;


        // emails sent count -- since start of the subscription
        public long MonthlySMSCreditsRemaining { get; set; } = 0;
        public long MonthlySMSCreditsUsed { get; set; } = 0;
        public long AddOnMonthlySMSCreditsPurchased { get; set; } = 0;

        public long EmailCount { get; set; } = 0;

        // emails sent -- this month
        public long MonthlyEmailsSent { get; set; } = 0;

        // emails remaining for the month = (MonthlyEmailAllowance + AddOnMonthlyEmailAllowance) - MonthlyEmailsSent
        public long MonthlyEmailRemaining { get; set; } = 0;
        
        // Additional add on monthly emails - this will be updated on successful billing - unit price * number of addons quantity 
        public long AddOnMonthlyEmailsPurchased { get; set; } = 0;

        // overage monthly allowance = (MonthlyEmailAllowance + AddOnMonthlyEmailAllowance) - MonthlyEmailsSent    
        public long MonthlyEmailOverage { get; set; } = 0;


        // this is tracks paid priority support
        public bool AddOnMonthlyPrioritySupport { get; set; } = false;


        // this is tracks paid AI capabilities
        public bool AddOnMonthlyAICapabilities { get; set; } = false;


        // this is tracks paid Offline BI capabilities
        public bool AddOnMonthlyBICapabilities { get; set; } = false;


        // this is tracks paid branding
        public bool AddOnMonthlyBranding { get; set; } = false;
    }
}
