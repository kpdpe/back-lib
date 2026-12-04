using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class JourneyActionType
    {
        //
        // Generic actions
        //
        public const string Approve =
            "approve";

        public const string Reject =
            "reject";

        public const string Edit =
            "edit";

        public const string Regenerate =
            "regenerate";

        public const string MakeChanges =
            "make_changes";

        public const string StartJourney = "start_journey";
        //
        // Campaign actions
        //
        public const string GenerateCampaignDraft =
            "generate_campaign_draft";

        public const string ModifyCampaignRecommendation =
            "modify_campaign_recommendation";

        public const string EditCampaignDraft =
            "edit_campaign_draft";

        public const string RegenerateCampaignDraft =
            "regenerate_campaign_draft";

        public const string PublishCampaign =
            "publish_campaign";

        public const string RetryPublishCampaign =
            "retry_publish_campaign";

    public const string ViewCampaign =
            "view_campaign";


    //
    // Event actions
    //
        public const string GenerateEventRecommendation =
            "generate_event_recommendation";

        public const string ModifyEventRecommendation =
            "modify_event_recommendation";

        public const string GenerateEventDraft =
            "generate_event_draft";

        public const string EditEventDraft =
            "edit_event_draft";

        public const string PublishEvent =
            "publish_event";


        //
        // Auction actions
        //
        public const string GenerateAuctionDraft =
            "generate_auction_draft";

        public const string EditAuctionDraft =
            "edit_auction_draft";

        public const string PublishAuction =
            "publish_auction";


        //
        // Raffle actions
        //
        public const string GenerateRaffleDraft =
            "generate_raffle_draft";

        public const string EditRaffleDraft =
            "edit_raffle_draft";

        public const string PublishRaffle =
            "publish_raffle";


        //
        // Store actions
        //
        public const string GenerateStoreDraft =
            "generate_store_draft";

        public const string EditStoreDraft =
            "edit_store_draft";

        public const string PublishStore =
            "publish_store";


        //
        // Membership actions
        //
        public const string GenerateMembershipDraft =
            "generate_membership_draft";

        public const string EditMembershipDraft =
            "edit_membership_draft";

        public const string PublishMembership =
            "publish_membership";


        //
        // Miscellaneous
        //
        public const string Share =
            "share";

        public const string CopyLink =
            "copy_link";

        public const string DownloadQRCode =
            "download_qrcode";

        public const string DownloadPoster =
            "download_poster";

        public const string CreateOutreachPlan =
            "create_outreach_plan";

        public const string GenerateOutreachAssets =
            "generate_outreach_assets";

        public const string ApproveOutreachAssets =
            "approve_outreach_assets";

        public const string EditOutreachAssets =
            "edit_outreach_assets";

        public const string ScheduleOutreachTasks =
            "schedule_outreach_tasks";

        public const string ModifyOutreachRecommendation =
            "modify_outreach_recommendation";

        public const string GenerateOutreachRecommendation =
            "generate_outreach_recommendation";

        public const string PublishOutreach =
            "publish_outreach";

        public const string MonitorOutreach = 
            "monitor_outreach";

        public const string CompleteOutreach = 
            "complete_outreach";

        public const string GenerateCampaignRecommendation =
            "generate_campaign_recommendation";

        public const string SubmitJourneyIntake =
            "submit_journey_intake";

        public const string GenerateRecommendation =
            "generate_recommendation";

        public const string SuggestAnotherCampaignName =
            "suggest_another_campaign_name";

        public const string ResumeJourney =
            "resume_journey";

        public const string StopJourney =
            "stop_journey";
    }
}
