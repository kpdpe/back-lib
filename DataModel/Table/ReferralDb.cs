using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("Referral")]
    public class ReferralDb
    {
        [PrimaryKey]
        public string ReferralID { get; set; } = DefaultValue.EMPTY_STRING;

        // account_id - who did the refer
        public string ReferrerID { get; set; } = DefaultValue.EMPTY_STRING;

        // account_id - who received the referral
        public string RefereeID { get; set; } = DefaultValue.EMPTY_STRING;

        // referee name - organization's name
        public string RefereeName { get; set; } = DefaultValue.EMPTY_STRING;

        // subscription - organization's subscription: plan(frequency)
        public string RefereeSubscription { get; set; } = DefaultValue.EMPTY_STRING;

        // referral code of the referrer account
        public string ReferralCode { get; set; } = DefaultValue.EMPTY_STRING;

        // referral program id
        public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;

        // referral program name
        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        // lifecycle
        public bool IsActive { get; set; } = true;
        public DateTime? StartDate { get; set; } = null;
        public DateTime? EndDate { get; set; } = null;

        // signup | admin | import | code_entry | campaign | subscription
        public string AttributionSource { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date -- date of the referral
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last updated
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}