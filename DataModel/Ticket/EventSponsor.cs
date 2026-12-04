using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;

public class EventSponsor
{
    [JsonProperty("event_sponsor_id")]
    public string EventSponsorID
    {
        get;
        set;
    } = DefaultValue.EMPTY_STRING;

    [JsonProperty("event_id")]
    public string EventID
    {
        get;
        set;
    } = DefaultValue.EMPTY_STRING;

    [JsonProperty("sponsorship_package_id")]
    public string SponsorshipPackageID
    {
        get;
        set;
    } = DefaultValue.EMPTY_STRING;

    [JsonProperty("sponsor_name")]
    public string SponsorName
    {
        get;
        set;
    } = DefaultValue.EMPTY_STRING;

    [JsonProperty("contact_name")]
    public string ContactName
    {
        get;
        set;
    } = DefaultValue.EMPTY_STRING;

    [JsonProperty("email")]
    public string Email
    {
        get;
        set;
    } = DefaultValue.EMPTY_STRING;

    [JsonProperty("phone")]
    public string Phone
    {
        get;
        set;
    } = DefaultValue.EMPTY_STRING;

    [JsonProperty("logo_url")]
    public string LogoUrl
    {
        get;
        set;
    } = DefaultValue.EMPTY_STRING;

    [JsonProperty("website_url")]
    public string WebsiteUrl
    {
        get;
        set;
    } = DefaultValue.EMPTY_STRING;

    [JsonProperty("amount")]
    public decimal Amount
    {
        get;
        set;
    } = 0;

    [JsonProperty("included_admissions")]
    public long IncludedAdmissions
    {
        get;
        set;
    } = 0;

    [JsonProperty("admissions_claimed")]
    public long AdmissionsClaimed
    {
        get;
        set;
    } = 0;

    [JsonProperty("giving_record_id")]
    public string GivingRecordID
    {
        get;
        set;
    } = DefaultValue.EMPTY_STRING;

    [JsonProperty("status")]
    public string Status
    {
        get;
        set;
    } = DefaultValue.EMPTY_STRING;

    [JsonProperty("create_date")]
    public DateTime CreateDate
    {
        get;
        set;
    } = DateTime.UtcNow;
}