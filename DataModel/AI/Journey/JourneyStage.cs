namespace ScanPay.DataModel.Model
{
    public static class JourneyStage
    {
        // ==========================================================
        // Generic
        // ==========================================================

        public const string Discovery =
            "discovery";

        public const string RecommendStrategy =
            "recommend_strategy";

        public const string ReviewApproval =
            "review_approval";

        public const string Published =
            "published";

        public const string Completed =
            "completed";

        // ==========================================================
        // Campaign Journey
        // ==========================================================

        public const string CampaignDraft =
            "campaign_draft";

        public const string CampaignDraftReview =
            "campaign_draft_review";

        public const string PublishCampaign =
            "publish_campaign";

        // ==========================================================
        // Auction Journey
        // ==========================================================

        public const string AuctionDraft =
            "auction_draft";

        public const string AuctionDraftReview =
            "auction_draft_review";

        public const string PublishAuction =
            "publish_auction";

        // ==========================================================
        // AuctionItem Journey
        // ==========================================================

        public const string AuctionItemDraft =
            "auction_item_draft";

        public const string AuctionItemDraftReview =
            "auction_item_draft_review";

        public const string PublishAuctionItem =
            "publish_auction_item";

        // ==========================================================
        // Raffle Journey
        // ==========================================================

        public const string RaffleDraft =
            "raffle_draft";

        public const string RaffleDraftReview =
            "raffle_draft_review";

        public const string PublishRaffle =
            "publish_raffle";

        // ==========================================================
        // RafflePrize Journey
        // ==========================================================

        public const string RafflePrizeDraft =
            "raffle_prize_draft";

        public const string RafflePrizeDraftReview =
            "raffle_prize_draft_review";

        public const string PublishRafflePrize =
            "publish_raffle_prize";

        // ==========================================================
        // Event Journey
        // ==========================================================

        public const string EventDraft =
            "event_draft";

        public const string EventDraftReview =
            "event_draft_review";

        public const string PublishEvent =
            "publish_event";

        // ==========================================================
        // Store Journey
        // ==========================================================

        public const string StoreDraft =
            "store_draft";

        public const string StoreDraftReview =
            "store_draft_review";

        public const string PublishStore =
            "publish_store";

        // ==========================================================
        // StoreProduct Journey
        // ==========================================================

        public const string StoreProductDraft =
            "store_product_draft";

        public const string StoreProductDraftReview =
            "store_product_draft_review";

        public const string PublishStoreProduct =
            "publish_store_product";

        // ==========================================================
        // Workshop Journey
        // ==========================================================

        public const string WorkshopDraft =
            "workshop_draft";

        public const string WorkshopDraftReview =
            "workshop_draft_review";

        public const string PublishWorkshop =
            "publish_workshop";


        // ==========================================================
        // Channel Outreach Journey
        // ==========================================================

        /// <summary>
        /// AI has generated the outreach strategy.
        /// </summary>
        public const string OutreachRecommendation =
            "outreach_recommendation";

        /// <summary>
        /// AI has generated editable outreach content.
        /// </summary>
        public const string OutreachDraft =
            "outreach_draft";

        /// <summary>
        /// User is reviewing/editing outreach content.
        /// </summary>
        public const string ReviewOutreachDraft =
            "review_outreach_draft";

        /// <summary>
        /// Outreach content is being scheduled.
        /// </summary>
        public const string ScheduleOutreach =
            "schedule_outreach";

        /// <summary>
        /// Outreach has been published to channels.
        /// </summary>
        public const string PublishOutreach =
            "publish_outreach";

        /// <summary>
        /// Outreach execution is being monitored.
        /// </summary>
        public const string MonitorOutreach =
            "monitor_outreach";

        /// <summary>
        /// AI is recommending optimizations based on results.
        /// </summary>
        public const string OptimizeOutreach =
            "optimize_outreach";
    }
}
