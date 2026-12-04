using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Organization.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.CRM.Model;

public static class EmailDocumentResources
{
    public static void RequireOwner(string owner, string runway, string organizationId, string expectedRunway)
    {
        if (string.IsNullOrWhiteSpace(organizationId) || owner != organizationId || runway != expectedRunway)
            throw ResponseStatusFactory.Forbidden("This email resource is unavailable to the current organization.");
    }

    public static async Task ResolveAsync(EmailDocument document, string organizationId, ILambdaContext context,
        Func<string, Task<CampaignDb>> readCampaign = null, Func<string, Task<EventDb>> readEvent = null,
        Func<string, Task<ClassDb>> readClass = null, Func<string, Task<OrganizationDb>> readOrganization = null,
        Func<string, Task<AccountDb>> readAccount = null, string runwayOverride = null, bool allowUnboundResources = false)
    {
        EmailDocumentRenderer.Validate(document, allowUnboundResources);
        var blocks = EmailDocumentRenderer.AllBlocks(document).Where(block => block.CallToAction == null && EmailDocumentRenderer.ResourceKinds.ContainsKey(block.Type) && !(allowUnboundResources && string.IsNullOrEmpty(block.ResourceId))).ToList();
        if (blocks.Select(block => block.ResourceType + ":" + block.ResourceId).Distinct().Count() > 30)
            throw ResponseStatusFactory.BadRequest("An email can reference at most 30 distinct resources.");
        if (blocks.Count == 0) return;
        string runway = runwayOverride ?? AWSBaseClass.GetAlias(context);
        readCampaign ??= id => DbCRUD<CampaignDb>.ReadConsistentAsync(id, context);
        readEvent ??= id => DbCRUD<EventDb>.ReadConsistentAsync(id, context);
        readClass ??= id => DbCRUD<ClassDb>.ReadConsistentAsync(id, context);
        readOrganization ??= id => DbCRUD<OrganizationDb>.ReadConsistentAsync(id, context);
        readAccount ??= id => DbCRUD<AccountDb>.ReadConsistentAsync(id, context);
        var cache = new Dictionary<string, object>();
        AccountDb account = null;
        OrganizationDb organization = null;

        async Task<AccountDb> Account()
        {
            account ??= await readAccount(organizationId);
            if (account == null || account.AccountID != organizationId || account.Runway != runway)
                throw ResponseStatusFactory.Forbidden("Organization settings are unavailable.");
            return account;
        }
        async Task<string> DateLabel(DateTime? instant, bool show)
        {
            if (!show || !instant.HasValue || instant.Value == DateTime.MinValue) return "";
            organization ??= await readOrganization(organizationId);
            if (organization == null || organization.AccountID != organizationId)
                throw ResponseStatusFactory.Forbidden("Organization time zone is unavailable.");
            string zone = OrganizationTimeZone.Resolve(organization.GeoInfo?.TimeZoneName, (await Account()).IANATimeZone);
            if (zone == null) throw ResponseStatusFactory.BadRequest("Configure the organization time zone before including event dates.");
            var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(instant.Value, DateTimeKind.Utc), TimeZoneInfo.FindSystemTimeZoneById(zone));
            return local.ToString("MMM d, yyyy h:mm tt", CultureInfo.InvariantCulture) + " (" + zone + ")";
        }
        foreach (var block in blocks)
        {
            string key = block.ResourceType + ":" + block.ResourceId;
            var resource = new EmailBlockResource();
            if (block.ResourceType == "campaign")
            {
                if (!cache.TryGetValue(key, out var item)) cache[key] = item = await readCampaign(block.ResourceId);
                var campaign = item as CampaignDb;
                if (campaign == null || campaign.CampaignID != block.ResourceId) throw ResponseStatusFactory.Forbidden("Campaign is unavailable.");
                RequireOwner(campaign.AccountID, campaign.Runway, organizationId, runway);
                resource.Title = campaign.CampaignName;
                resource.Summary = PlainDescription(campaign.Description);
                resource.ImageUrl = campaign.ImageUrl;
                resource.Goal = Math.Max(0, campaign.GoalAmount);
                resource.Raised = Math.Max(0, campaign.AmountCollected);
                if (block.Type == "campaign-deadline") resource.DateLabel = await DateLabel(campaign.EndDate, true);
                resource.Url = block.Type == "sponsorship-cta" ? FormatValue.SponsorUrl(organizationId, campaign.CampaignID, context)
                    : FormatValue.CampaignUrl(organizationId, campaign.CampaignID, context);
                if (block.Type == "campaign-progress")
                {
                    string currency = (await Account()).CurrencyCode?.ToUpperInvariant() ?? "";
                    if (!Regex.IsMatch(currency, "^[A-Z]{3}$")) throw ResponseStatusFactory.BadRequest("Organization currency is unavailable.");
                    resource.Currency = currency;
                }
            }
            else if (block.ResourceType == "class")
            {
                if (!cache.TryGetValue(key, out var item)) cache[key] = item = await readClass(block.ResourceId);
                var workshop = item as ClassDb;
                if (workshop == null || workshop.ClassID != block.ResourceId) throw ResponseStatusFactory.Forbidden("Workshop is unavailable.");
                RequireOwner(workshop.AccountID, workshop.Runway, organizationId, runway);
                resource.Title = workshop.Name;
                resource.Summary = PlainDescription(workshop.Description);
                resource.Url = FormatValue.ClassUrl(organizationId, workshop.ClassID, context);
                resource.ImageUrl = workshop.ImageUrl;
            }
            else
            {
                if (!cache.TryGetValue(key, out var item)) cache[key] = item = await readEvent(block.ResourceId);
                var eventRecord = item as EventDb;
                if (eventRecord == null || eventRecord.EventID != block.ResourceId) throw ResponseStatusFactory.Forbidden("Event is unavailable.");
                RequireOwner(eventRecord.AccountID, eventRecord.Runway, organizationId, runway);
                bool typeMatches = block.ResourceType == "event" ? eventRecord.EventType is "ticket" or "event"
                    : eventRecord.EventType == block.ResourceType;
                if (!typeMatches) throw ResponseStatusFactory.BadRequest("The selected resource does not match this block.");
                resource.Title = eventRecord.Name;
                resource.Summary = PlainDescription(eventRecord.Description);
                resource.ImageUrl = eventRecord.ImageUrl;
                resource.Location = eventRecord.LocationName;
                resource.DateLabel = await DateLabel(eventRecord.EventDateTime, block.ShowDate && block.ResourceType == "event");
                resource.Url = block.ResourceType switch
                {
                    "raffle" => FormatValue.RaffleUrl(organizationId, eventRecord.EventID, context),
                    "auction" => FormatValue.AuctionUrl(organizationId, eventRecord.EventID, context),
                    _ => FormatValue.EventUrl(organizationId, eventRecord.EventID, context)
                };
            }
            block.Resource = resource;
        }
    }

    private static string PlainDescription(string value)
    {
        value ??= "";
        if (value.Length > 100000) value = value.Substring(0, 100000);
        string text = WebUtility.HtmlDecode(Regex.Replace(value, "<[^>]*>", " ", RegexOptions.None, TimeSpan.FromSeconds(1))).Trim();
        return text.Length > 3000 ? text.Substring(0, 3000) : text;
    }
}
