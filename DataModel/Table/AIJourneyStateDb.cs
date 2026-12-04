using Newtonsoft.Json;
using ScanPay.AI.Model;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    [Alias("AIJourneyState")]
    public class AIJourneyStateDb
    {
        public string? CreationSource { get; set; }

        [PrimaryKey]
        public string JourneyInstanceID { get; set; }
            = DefaultValue.EMPTY_STRING;

        public string ConversationID { get; set; }
            = DefaultValue.EMPTY_STRING;

        public string OrganizationID { get; set; }
            = DefaultValue.EMPTY_STRING;

        public string UserID { get; set; }
            = DefaultValue.EMPTY_STRING;

        // HELP_ME_RAISE_MONEY
        // CREATE_EVENT
        // THANK_DONORS
        // REPORTING
        public string JourneyType { get; set; }
            = DefaultValue.EMPTY_STRING;

        // DISCOVERY
        // RECOMMEND_STRATEGY
        // CREATE_DRAFT
        // REVIEW_APPROVAL
        // COMPLETED
        public string Stage { get; set; }
            = DefaultValue.EMPTY_STRING;

        // active
        // waiting_for_user
        // waiting_for_approval
        // completed
        // failed
        public string StatusState { get; set; }
            = DefaultValue.EMPTY_STRING;

        // journey-specific parameters
        public Dictionary<string, object?> Parameters { get; set; } = new();

        public List<string> MissingParameters { get; set; } = new();

        public Approval? PendingApproval { get; set; }
            = null;

        public AICreatedResource? CreatedResource { get; set; }
            = null;

        public string LastUserMessage { get; set; }
            = DefaultValue.EMPTY_STRING;

        public string LastAssistantMessage { get; set; }
            = DefaultValue.EMPTY_STRING;

        public int Version { get; set; } = 1;

        public DateTime CreateDate { get; set; }
            = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; }
            = DefaultValue.UtcNow();

        // optional TTL/archive support
        public DateTime? ExpirationDate { get; set; }

        public string AccountID { get; set; }
            = DefaultValue.EMPTY_STRING;

        public string CreatedByAccountID { get; set; }
            = DefaultValue.EMPTY_STRING;

        public string LastUpdatedByAccountID { get; set; }
            = DefaultValue.EMPTY_STRING;

        public int JourneyCompletionPercent { get; set; } = 0;

        public CampaignDraft? DraftCampaign { get; set; } = null;

        public EventPlanDraft? EventPlanDraft { get; set; } = null;

        public RaffleDraft? RaffleDraft { get; set; } = null;

        public AuctionDraft? AuctionDraft { get; set; } = null;

        public WorkshopDraft? WorkshopDraft { get; set; } = null;

        public StoreProductDraft? StoreProductDraft { get; set; } = null;

        public StoreDraft? StoreDraft { get; set; } = null;

        public string EventFundraiserType { get; set; } = DefaultValue.EMPTY_STRING;

        public string ParentJourneyInstanceID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ParentJourneyType { get; set; } = DefaultValue.EMPTY_STRING;


        public string ParentResourceType { get; set; } = DefaultValue.EMPTY_STRING;
        
        public string ParentResourceID { get; set; } = DefaultValue.EMPTY_STRING;


        public string RecommendationJson { get; set; } = DefaultValue.EMPTY_STRING;

        public string AssetsJson { get; set; } = DefaultValue.EMPTY_STRING;


        public string OutreachRecommendationJson { get; set; } = DefaultValue.EMPTY_STRING;


        public string OutreachAssetsJson { get; set; } = DefaultValue.EMPTY_STRING;


        public string OutreachDraftJson { get; set; } = DefaultValue.EMPTY_STRING;

        public string TargetResourceType { get; set; }
            = DefaultValue.EMPTY_STRING;

        public string TargetResourceID { get; set; }
            = DefaultValue.EMPTY_STRING;

        public string TargetResourceName { get; set; }
            = DefaultValue.EMPTY_STRING;

        public string TargetResourceUrl { get; set; }
            = DefaultValue.EMPTY_STRING;

        public Dictionary<string, object?> TargetResourceMetadata { get; set; } = new();

        public string Channel { get; set; } = DefaultValue.EMPTY_STRING;

        public string ChannelID { get; set; } = DefaultValue.EMPTY_STRING;

        public string RecommendationID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}