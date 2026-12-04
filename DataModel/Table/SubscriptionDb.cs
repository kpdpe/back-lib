using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    [Alias("Subscription")]
    public class SubscriptionDb
    {
        // SubscriptionID = {AccountType}-{Name}
        [PrimaryKey]
        public string SubscriptionID { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the subscription -- unique per account type 
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // type of account 
        public string AccountType { get; set; } = DefaultValue.EMPTY_STRING;

        // date created 
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // date last updated
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // string = billing_cycle / decimal = price
        public Dictionary<string, decimal> Prices { get; set; } = new Dictionary<string, decimal>(); 

        // number of allowable campaign
        public long CampaignAllowance { get; set; } = 0;

        // number of allowable store
        public long StoreAllowance { get; set; } = 0;

        // inventory tracking for the store
        public bool StoreTracking { get; set; } = false;

        // number of allowable event tickets
        public long TicketAllowance { get; set; } = 0;

        // number of allowable classes for the organization
        public long ClassAllowance { get; set; } = 0;

        // number of allowable user/staff accounts for the organization 
        public long StaffAllowance { get; set; } = 0;

        // number of allowable raffles for the organization 
        public long RaffleAllowance { get; set; } = 0;

        // number of allowable auction for the organization 
        public long AuctionAllowance { get; set; } = 0;

        public long SMSCreditsAllowance { get; set; } = 0;

        // CRM feature
        public string CRMFeatureSupported { get; set; } = CRMFeature.TypeToString(CRMFeature.Type.Limited);

        // reporting feature
        public string ReportingFeatureSupported { get; set; } = ReportingFeature.TypeToString(ReportingFeature.Type.Limited);

        // number of allowable emails monthly 
        public long MonthlyEmailAllowance { get; set; } = 0;

        // number of allowable contacts 
        public long ContactAllowance { get; set; } = 0;

        // number of automated triggers 
        public long AutomatedTriggersAllowance { get; set; } = 0;

        // nonprofit orgs community  
        public bool CommunitySupport { get; set; } = false;

        // online BI - operational dashboard
        public bool OnlineBI { get; set; } = false;

        // offline BI - operational dashboard
        public bool OfflineBI { get; set; } = false;

        // AI
        public bool AI { get; set; } = false;

        // environment
        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Development);

        // name of the application
        public string AppName { get; set; } = AppNames.NameToString(AppNames.Name.GiveAnywhere);

        // allow campaign to designate a bank account to receive funds
        public bool DesignateBankAccount { get; set; } = false;

        // allow user access to operational dashboard
        public bool OperationalInsights { get; set; } = false;

        // allow user access to the CRM
        public bool CRMMetrics { get; set; } = false;

        public Dictionary<string, FeeStructure>? ChannelFees { get; set; } = null;

        // message for the benefits of this subscription
        public string BenefitsMessage { get; set; } = DefaultValue.EMPTY_STRING;

        // upsell message when user is at their limit
        public string UpsellMessage { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
