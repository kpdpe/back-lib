using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{

    [Alias("Organization")]
    public class OrganizationDb
    {
        [PrimaryKey]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastModifiedDate { get; set; } = DefaultValue.UtcNow();

        public string Settings { get; set; } = DefaultValue.EMPTY_STRING;

        public string IncorporationDate { get; set; } = "";
        public string RegistrationType { get; set; } = "";

        public string Industry { get; set; } = DefaultValue.EMPTY_STRING;

        public string BusinessType { get; set; } = DefaultValue.EMPTY_STRING;

        public string BusinessCategory { get; set; } = DefaultValue.EMPTY_STRING;

        public string WebsiteUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string LogoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string PrintLogoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // Either a pending job token, a failure marker or the generated sibling PNG URL.
        public string EnhancedLogo { get; set; } = DefaultValue.EMPTY_STRING;

        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string DisplayName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        public string PhoneNumber { get; set; } = DefaultValue.EMPTY_STRING;

        // transaction model 
        public string RevenueModel { get; set; } = TransactionRevenueType.TypeToString(TransactionRevenueType.Type.PayerCover);

        public string IntakeRules { get; set; } = "{\"require_email\":true,\"require_tips\":false, \"require_tracking_codes\":false}";
        
        // prepare to move away from IntakeRules 
        public Dictionary<string, bool> IntakeRequirements { get; set; } = new Dictionary<string, bool>()
                { {"require_email", true}, {"require_tips", false}, {"require_tracking_codes", false}};

        public string EIN { get; set; } = DefaultValue.EMPTY_STRING;

        public string EINFormatted { get; set; } = DefaultValue.EMPTY_STRING;

        public string Address { get; set; } = DefaultValue.EMPTY_STRING;

        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public string Tagline { get; set; } = "Making a difference in our community.";

        public long Likes { get; set; } = 0;

        // list of keywords
        public string Keywords { get; set; } = DefaultValue.EMPTY_STRING;

        // list of coveragearea
        public string CoverageAreas { get; set; } = DefaultValue.EMPTY_STRING;

        // list of careof
        public string CareOfs { get; set; } = DefaultValue.EMPTY_STRING;

        public string CharityID { get; set; } = DefaultValue.EMPTY_STRING;

        public Dictionary<string, Incentives> AvailableIncentives { get; set; } = new Dictionary<string, Incentives>()
                { {RunwayType.TypeToString(RunwayType.Type.Dev), new Incentives()}, {RunwayType.TypeToString(RunwayType.Type.Prod), new Incentives()}, {RunwayType.TypeToString(RunwayType.Type.Development), new Incentives()}};

        // store segmented group query result count - string = group_id / long = result count 
        public Dictionary<string, long> SegmentedGroupCount { get; set; } = new Dictionary<string, long>();

        // date and time last updated
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        // cancelled, suspended,...,etc. 
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

        // define action status to manage the account - failed payment
        public string RequireAction { get; set; } = RequireActionType.TypeToString(RequireActionType.Type.None);

        // define action status to manage the account - failed payment
        public string RequireActionReason { get; set; } = DefaultValue.EMPTY_STRING;

        // geo info for the NPO
        public GeoInfo? GeoInfo { get; set; } = null;

        // referral code designated for the organization
        public string ReferralCode { get; set; } = DefaultValue.EMPTY_STRING;

        // default payout bank account 
        public ExternalBankAccount? DefaultExternalBankAccount { get; set; } = null;


        // short code for the contact list tinyurl 
        public string ContactListShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        // community_id pening for the organization
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        // list of channel processing fees
        public Dictionary<string, FeeStructure>? CustomChannelFees { get; set; } = null;

        // custom subscription
        public Subscription? CustomSubscription { get; set; } = null;

        // qrcode url for the contact list
        public string ContactQRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // all external sponsorship - if true, don't need platform account to receive sponsorships
        public bool AllExternalSponsorship{ get; set; } = true;

        // requires tax exempt status verification
        public bool TaxExemptVerificationFailed { get; set; } = false;

        // balance due for the organization - this happens when there is a chargeback or fee reversal or payment to platform fails. 
        public decimal ReceivableBalanceDue { get; set; } = 0;

        // personalization settings
        public PersonalizationSettings PersonalizationSettings { get; set; } = new PersonalizationSettings();

        // call to action button
        public CallToActionButtons CallToActionButtons { get; set; } = new CallToActionButtons();
        
        // url friendly name
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        // code for the class... support UI instead of asking for guuid
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        // webhook url
        public WebhookSetting? WebhookUrl { get; set; } = null;

        // purpose statement - use with generative ai 
        public string PurposeStatement { get; set; } = DefaultValue.EMPTY_STRING;

        // list of self selected organization types
        public List<OrganizationType> Types { get; set; } = new List<OrganizationType>();

        public string AIRecommendationID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;
    }
}
