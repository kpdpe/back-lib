using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

[Alias("ReferralAttribution")]
public class ReferralAttributionDb
{
    [PrimaryKey]
    public string RefereeID { get; set; } = DefaultValue.EMPTY_STRING;

    public string ReferrerID { get; set; } = DefaultValue.EMPTY_STRING;

    public string Subscription { get; set; } = DefaultValue.EMPTY_STRING;

    public string RefereeName { get; set; } = DefaultValue.EMPTY_STRING;

    public string ReferralCode { get; set; } = DefaultValue.EMPTY_STRING;

    // immutable FK
    public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;

    // business identifier
    public string ProgramCode { get; set; } = DefaultValue.EMPTY_STRING;

    // historical display snapshot
    public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

    public string AttributionSource { get; set; } = DefaultValue.EMPTY_STRING;

    public DateTime CreateDate { get; set; }

    public DateTime LastUpdate { get; set; }

    public long ReferralActivatedDateEpochMs { get; set; }

    public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
}
