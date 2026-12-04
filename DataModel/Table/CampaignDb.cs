using Amazon.Runtime.Internal.Transform;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("Campaign")]
    public class CampaignDb
    {
        [PrimaryKey]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // Original creation provenance. Set only when the record is first created.
        public string? CreationSource { get; set; }
        public string? CreatedByUserID { get; set; }
        public string? SourceJourneyID { get; set; }
        public string? SourceRecommendationID { get; set; }

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string AccountStatusKey { get; set; } = DefaultValue.EMPTY_STRING;

        public long CreateDateEpochMs { get; set; } = 0;

        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime? StartDate { get; set; } = null;

        public DateTime? EndDate { get; set; } = null;

        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

        public string QRCodeS3Path { get; set; } = DefaultValue.EMPTY_STRING;

        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string PosterUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string Tagline { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal GoalAmount { get; set; } = 0;

        public decimal AmountCollected { get; set; } = 0;

        public long CollectedCount { get; set; } = 0;

        public long Likes { get; set; } = 0;

        public long PosterDownloadCount { get; set; } = 0;

        public long QRCodeDownloadCount { get; set; } = 0;

        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public bool HasTargetGoal { get; set; } = false;

        public bool HasTargetTimeframe { get; set; } = false;

        public bool ShowDetails { get; set; } = false;

        public bool SocialMediaSharing { get; set; } = true;

        public bool ShowFullPage { get; set; } = true;

        public bool ShowCampaign { get; set; } = false;

        public long ReferenceCount { get; set; } = 0;

        // date and time last updated
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        // give now url
        public string GiveNowUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // give now tinyurl
        public string GiveNowTinyUrlShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        // tiny url -- with short code
        public string TinyUrlShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public bool AllowDonorCreateTeam { get; set; } = true;

        public CallToActionButtons CallToActionButtons { get; set; } = new CallToActionButtons();

        // url friendly name
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        // code for the class... support UI instead of asking for guuid
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        public static string BuildAccountStatusKey(string accountID, string statusState)
        {
            return $"{accountID ?? DefaultValue.EMPTY_STRING}#{statusState ?? DefaultValue.EMPTY_STRING}";
        }

        public void EnsureDashboardIndexFields()
        {
            AccountStatusKey = BuildAccountStatusKey(AccountID, StatusState);

            DateTime createDate =
                CreateDate == default
                    ? DefaultValue.UtcNow()
                    : CreateDate;

            CreateDateEpochMs =
                new DateTimeOffset(
                    DateTime.SpecifyKind(
                        createDate,
                        DateTimeKind.Utc))
                    .ToUnixTimeMilliseconds();
        }
    }
}
