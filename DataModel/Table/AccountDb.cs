using System;
using System.Collections.Generic;
using System.Text;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using ScanPay.Utility.Model.AWS;

namespace ScanPay.DataModel.Model
{
    [Alias ("Account")]
    public class AccountDb
    {
        [PrimaryKey]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountNumber { get; set; } = DefaultValue.EMPTY_STRING;

        // Only platform administrators may designate an organization for Operations Management.
        public bool IsPlatformAccount { get; set; } = false;

        public DateTime? CreateDate { get; set; } = DefaultValue.UtcNow();

        public string AccountType { get; set; } = Model.AccountType.TypeToString(Model.AccountType.Type.User);

        public SubscriptionInfo SubscriptionInfo { get; set; } = new SubscriptionInfo();

        public string AccountStatus { get; set; } = Model.AccountStatus.StatusToString(Model.AccountStatus.Status.Created);

        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Preference { get; set; } = DefaultValue.EMPTY_STRING;

        public string Profile { get; set; } = DefaultValue.EMPTY_STRING;

        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        public string SocialLogin { get; set; } = DefaultValue.EMPTY_STRING;

        public string SocialID { get; set; } = DefaultValue.EMPTY_STRING;

        public string CountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(DataModel.Model.CountryCode.Type.US);

        public string CurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        public string ProcessorToken { get; set; } = DefaultValue.EMPTY_STRING;

        // depricate later - no need for diff runway tokens
        public string ProcessorRunwayToken { get; set; } = "{\"development\":\"\",\"dev\":\"\",\"prod\":\"\",\"sandbox\":\"\"}";

        // depricate later - no need for diff runway tokens
        public Dictionary<string, string> ProcessorRunwayTokens { get; set; } = new Dictionary<string, string>()
                { {RunwayType.TypeToString(RunwayType.Type.Dev), ""}, {RunwayType.TypeToString(RunwayType.Type.Prod), ""}, {RunwayType.TypeToString(RunwayType.Type.Development), ""}};

        public string Last4SSN { get; set; } = DefaultValue.EMPTY_STRING;

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        public string Location { get; set; } = DefaultValue.EMPTY_STRING;

        public string  Bio{ get; set; } = DefaultValue.EMPTY_STRING;

        public string Partner { get; set; } = DefaultValue.EMPTY_STRING;

        public double Latitude { get; set; } = 0.0;

        public double Longitude { get; set; } = 0.0;

        public string GeoCode { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Development);

        public string AppName { get; set; } = AppNames.NameToString(AppNames.Name.GiveAnywhere);

        // support marketing promotions
        public SubscriptionPromoCode? SubscriptionPromoCode { get; set; } = null;

        public bool BankTransferEnabled{ get; set; } = false;

        // define action status to manage the account
        public string RequireAction { get; set; } = RequireActionType.TypeToString(RequireActionType.Type.None);

        // date and time last updated
        public DateTime? LastUpdate { get; set; } = DateTime.UtcNow;

        // referral info
        public ReferralInfo? ReferralInfo { get; set; } = null;

        // account security settings
        public AccountSecuritySettings? SecuritySettings { get; set; } = null;

        // IANA time zone name to support time zone conversion since all datetime is stored in UTC
        public string IANATimeZone { get; set; } = DefaultValue.EMPTY_STRING;

        // short code for the referral tinyurl 
        public string ReferralShortCode { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
