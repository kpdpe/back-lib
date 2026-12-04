using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataModel.Model
{
    // Public link data deliberately contains no recipient phone, name or contact ID.
    [Alias("TextMessageLink")]
    public class TextMessageLinkDb
    {
        [PrimaryKey] public string MessageID { get; set; } = "";
        public string AccountID { get; set; } = "";
        public string AppName { get; set; } = "";
        public string Runway { get; set; } = "";
        public string TextMessageCampaignID { get; set; } = "";
        public string CampaignScopeKey { get; set; } = "";
        public string BatchID { get; set; } = "";
        public string ResourceID { get; set; } = "";
        public string ResourceType { get; set; } = "";
        public string DestinationUrl { get; set; } = "";
        public DateTime CreateDate { get; set; }
    }

    public static class SmsAttribution
    {
        public static string ExclusiveSocial(string socialID, string smsID)
        {
            if (FormatValue.NotEmptyValue(socialID) && FormatValue.NotEmptyValue(smsID))
                throw ResponseStatusFactory.BadRequest("Only one primary attribution source is allowed.");
            return socialID;
        }

        public static bool Matches(TextMessageLinkDb link, string organizationID, string campaignID,
            string appName, string runway) => MatchesResource(link, organizationID, campaignID, "campaign", appName, runway);

        public static bool MatchesResource(TextMessageLinkDb link, string organizationID, string resourceID,
            string resourceType, string appName, string runway) => link != null &&
            link.AccountID == organizationID && link.ResourceID == resourceID &&
            !string.IsNullOrWhiteSpace(resourceID) && resourceType is ("campaign" or "offering") && link.ResourceType == resourceType &&
            link.AppName == appName && link.Runway == runway;

        public static async Task<string> ValidateAsync(string messageID, string organizationID,
            string campaignID, ILambdaContext context) =>
            await ValidateResourceAsync(messageID, organizationID, campaignID, "campaign", context);

        public static async Task<string> ValidateResourceAsync(string messageID, string organizationID,
            string resourceID, string resourceType, ILambdaContext context)
        {
            if (FormatValue.EmptyValue(messageID)) return "";
            if (!Guid.TryParseExact(messageID, "D", out var id))
                throw ResponseStatusFactory.BadRequest("sms_message_id must be a GUID.");
            var link = await DbCRUD<TextMessageLinkDb>.ReadAsync(id.ToString(), context);
            if (!MatchesResource(link, organizationID, resourceID, resourceType, AWSBaseClass.GetAliasApp(context), AWSBaseClass.GetAlias(context)))
                throw ResponseStatusFactory.BadRequest("SMS attribution does not belong to this giving resource and organization.");
            var message = await DbCRUD<TextMessageDb>.ReadAsync(id.ToString(), context);
            if (message == null || !message.SentAtUtc.HasValue)
                throw ResponseStatusFactory.BadRequest("SMS attribution requires a dispatched message.");
            return id.ToString();
        }

        public static string AppendToUrl(string destination, string messageID)
        {
            if (FormatValue.EmptyValue(messageID) || string.IsNullOrWhiteSpace(destination)) return destination;
            if (!Guid.TryParseExact(messageID, "D", out var id))
                throw ResponseStatusFactory.BadRequest("smsid must be a GUID.");
            var builder = new UriBuilder(destination);
            var parts = new List<string>();
            foreach (var part in builder.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var key = Uri.UnescapeDataString(part.Split('=')[0]);
                if (!key.Equals("smsid", StringComparison.OrdinalIgnoreCase) &&
                    !key.StartsWith("social", StringComparison.OrdinalIgnoreCase)) parts.Add(part);
            }
            parts.Add("smsid=" + id);
            builder.Query = string.Join("&", parts);
            return builder.Uri.ToString();
        }
    }
}
