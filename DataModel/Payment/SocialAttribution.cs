using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataModel.Model
{
    // Read-only projection of the SocialPost table. Never save this projection.
    [Alias("SocialPost")]
    public class SocialPostAttributionRecord
    {
        [PrimaryKey]
        public string SocialPostID { get; set; } = "";
        public string AppName { get; set; } = "";
        public string Runway { get; set; } = "";
        public string AccountScopeKey { get; set; } = "";
        public string Status { get; set; } = "";
        public string OrganizationID { get; set; } = "";
        public string ResourceID { get; set; } = "";
        public string ResourceType { get; set; } = "";
        public List<string> Platforms { get; set; } = new();
    }

    [Alias("SocialPostDelivery")]
    public class SocialDeliveryAttributionRecord
    {
        [PrimaryKey] public string DeliveryID { get; set; } = "";
        public string SocialPostID { get; set; } = "";
        public string OrganizationID { get; set; } = "";
        public string AppName { get; set; } = "";
        public string Runway { get; set; } = "";
        public string AccountScopeKey { get; set; } = "";
        public DateTime? PublishedDateUtc { get; set; }
    }

    public static class SocialAttribution
    {
        public static string AppendToUrl(string destination, string postID, string deliveryID = "")
        {
            if (string.IsNullOrWhiteSpace(postID) || string.IsNullOrWhiteSpace(destination)) return destination;
            if (!Guid.TryParseExact(postID, "D", out var id))
                throw ResponseStatusFactory.BadRequest("socialpostid must be a GUID.");
            if (!string.IsNullOrEmpty(deliveryID) && !System.Text.RegularExpressions.Regex.IsMatch(deliveryID,
                "^(facebook|instagram|threads|x|linkedin|tiktok)-" + id.ToString() + "(?:-[0-9]+)?$", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                throw ResponseStatusFactory.BadRequest("socialdeliveryid does not belong to socialpostid.");
            var builder = new UriBuilder(destination);
            var parts = new List<string>();
            foreach (var part in builder.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var key = Uri.UnescapeDataString(part.Split('=')[0]);
                if (!key.Equals("socialpostid", StringComparison.OrdinalIgnoreCase) &&
                    !key.Equals("socialdeliveryid", StringComparison.OrdinalIgnoreCase) &&
                    !key.Equals("smsid", StringComparison.OrdinalIgnoreCase) && !key.Equals("smsat", StringComparison.OrdinalIgnoreCase) &&
                    !key.Equals("smsclickid", StringComparison.OrdinalIgnoreCase) && !key.Equals("smsvisitorid", StringComparison.OrdinalIgnoreCase))
                    parts.Add(part);
            }
            parts.Add("socialpostid=" + id.ToString());
            if (!string.IsNullOrEmpty(deliveryID)) parts.Add("socialdeliveryid=" + Uri.EscapeDataString(deliveryID.ToLowerInvariant()));
            builder.Query = string.Join("&", parts);
            return builder.Uri.ToString();
        }

        public static bool Matches(SocialPostAttributionRecord post, string organizationID, string campaignID)
        {
            return post != null && !string.IsNullOrWhiteSpace(campaignID) &&
                string.Equals(post.OrganizationID, organizationID, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(post.ResourceID, campaignID, StringComparison.OrdinalIgnoreCase);
        }

        public static bool MatchesEnvironment(SocialPostAttributionRecord post, string organizationID, string app, string runway) =>
            post != null && post.AppName == app && post.Runway == runway &&
            post.AccountScopeKey == app + ":" + runway + ":" + organizationID;

        public static async Task<string> ValidateAsync(string postID, string organizationID, string campaignID, ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(postID)) return "";
            if (!Guid.TryParseExact(postID, "D", out var id))
                throw ResponseStatusFactory.BadRequest("social_post_id must be a GUID.");
            var post = await DbCRUD<SocialPostAttributionRecord>.ReadAsync(id.ToString(), context);
            if (!Matches(post, organizationID, campaignID) || !MatchesEnvironment(post, organizationID,
                ScanPay.Utility.Model.AWS.AWSBaseClass.GetAliasApp(context), ScanPay.Utility.Model.AWS.AWSBaseClass.GetAlias(context)))
                throw ResponseStatusFactory.BadRequest("Social attribution requires a published post in this campaign, organization and environment.");
            // A partially completed multi-platform publication can have a valid delivery
            // even while its parent status is submission_unknown. Require actual evidence.
            int evaluated = 0;
            await foreach (var delivery in DbCRUD<SocialDeliveryAttributionRecord>.QueryAsync(new Amazon.DynamoDBv2.Model.QueryRequest
            {
                TableName = "SocialPostDelivery", IndexName = "SocialPostID-index",
                KeyConditionExpression = "SocialPostID = :post",
                ExpressionAttributeValues = new() { [":post"] = new Amazon.DynamoDBv2.Model.AttributeValue(id.ToString()) }
            }, context))
            {
                if (++evaluated > 2000) break;
                if (delivery.SocialPostID == post.SocialPostID && delivery.OrganizationID == post.OrganizationID &&
                    delivery.AppName == post.AppName && delivery.Runway == post.Runway && delivery.AccountScopeKey == post.AccountScopeKey &&
                    delivery.PublishedDateUtc.HasValue && delivery.PublishedDateUtc <= DateTime.UtcNow)
                    return id.ToString();
            }
            throw ResponseStatusFactory.BadRequest("Social attribution requires a published delivery.");
        }
    }
}
