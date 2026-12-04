using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class Subscription
    {
        [JsonProperty("Name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_type")]
        public string AccountType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // string = billing_cycle / decimal = price
        [JsonProperty("prices")]
        public Dictionary<string, decimal> Prices { get; set; } = new Dictionary<string, decimal>();

        // campaign allowance - set to max long as we will allow user to create as many campaigns as they want
        [JsonProperty("campaign_allowance")]
        public long CampaignAllowance = long.MaxValue;

        // store allowance - set to max long as we will allow user to create as many stores as they want 
        [JsonProperty("store_allowance")]
        public long StoreAllowance = 1;

        // ticket allowance - set to max long as we will allow user to create as many ticket events as they want 
        [JsonProperty("ticket_allowance")]
        public long TicketAllowance = 1;

        // class allowance - set to max long as we will allow user to create as many classes as they want 
        [JsonProperty("class_allowance")]
        public long ClassAllowance = 1;

        // staff allowance - set to max long as we will allow user to create as many staffs as they want 
        [JsonProperty("staff_allowance")]
        public long StaffAllowance = 1;

        // raffle allowance - set to max long as we will allow user to create as many raffles as they want 
        [JsonProperty("raffle_allowance")]
        public long RaffleAllowance = 1;

        // auction allowance - set to max long as we will allow user to create as many auctions as they want 
        [JsonProperty("auction_allowance")]
        public long AuctionAllowance = 1;

        // contact allowance - set to max long as we will allow user to upload as many contacts as they want 
        [JsonProperty("contact_allowance")]
        public long ContactAllowance = 500;

        // monthly email allowance - set to max long as we will allow user to send unlimited emails 
        [JsonProperty("monthly_email_allowance")]
        public long MonthlyEmailAllowance = 500;

        // monthly email allowance - set to max long as we will allow user to send unlimited emails 
        [JsonProperty("monthly_sms_credits_allowance")]
        public long MonthlySMSCreditsAllowance = 0;

        // CRM feature for different subscriptions
        [JsonProperty("crm_feature")]
        public string CRMFeatureSupported = CRMFeature.TypeToString(CRMFeature.Type.Basic);

        // reporting feature for different subscriptions
        [JsonProperty("reporting_feature")]
        public string ReportingFeatureSupported { get; set; } = ReportingFeature.TypeToString(ReportingFeature.Type.Basic);

        // online business intelligences - will add more features in the future... with AI support
        [JsonProperty("online_bi")]
        public bool OnlineBI { get; set; } = false;

        // offline business intelligences - will add more features in the future... with AI support
        [JsonProperty("offline_bi")]
        public bool OfflineBI { get; set; } = false;

        // allow user access to the store tracking feature - this is a free feature for all users
        [JsonProperty("store_tracking")]
        public bool StoreTracking = true;

        // allow user access to the CRM
        [JsonProperty("crm_metrics")]
        public bool CRMMetrics { get; set; } = false;

        // revenue model support - 9.5.2025
        // allow user to send emails to allowable subscribed contacts based on their subscription plan
        [JsonProperty("subscribed_contact_allowance")]
        public long SubscribedContactAllowance { get; set; } = 0;

        /// <summary>
        ///  should consolidate thise with reporting feature supported
        /// </summary>
        [JsonProperty("operational_reporting")]
        public bool OperationalReporting { get; set; } = false;

        /// <summary>
        ///  should consolidate thise with reporting feature supported
        /// </summary>
        // allow user access to operational dashboard
        [JsonProperty("operation_insights")]
        public bool OperationalInsights { get; set; } = false;

        // ai support - will add more features in the future... with AI support
        [JsonProperty("ai")]
        public bool AI { get; set; } = false;

        // allow user to designate their own bank account for a campaign for payouts
        [JsonProperty("designate_bank_account")]
        public bool DesignateBankAccount = false;

        // community support - access to community module to build community and engage with them
        [JsonProperty("community_support")]
        public bool CommunitySupport { get; set; } = false;

        // full crm metrics
        [JsonProperty("advance_crm_metrics")]
        public bool AdvanceCRMMetrics { get; set; } = false;

        [JsonProperty("channel_fees")]
        public Dictionary<string, FeeStructure>? ChannelFees { get; set; } = null;

        [JsonProperty("benefits_message")]
        public string BenefitsMessage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("upsell_message")]
        public string UpsellMessage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sms_credits_allowance")]
        public long SMSCreditsAllowance = 0;
    }
}
