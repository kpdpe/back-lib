using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

[Alias("ReferralCode")]
public class ReferralCodeDb
{
    [PrimaryKey]
    public string ReferralCode { get; set; } = DefaultValue.EMPTY_STRING;
    // ALWAYS normalized

    public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

    public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;
    public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

    public bool IsActive { get; set; } = true;

    public DateTime? StartDate { get; set; } = null;
    public DateTime? EndDate { get; set; } = null;

    public int MaxUseCount { get; set; } = 0;
    public int CurrentUseCount { get; set; } = 0;

    public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();
    public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

    public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
}