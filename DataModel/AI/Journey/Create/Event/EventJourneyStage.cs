using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class EventJourneyStage
    {
        public const string Discovery =
            "discovery";

        public const string RecommendStrategy =
            "recommend_strategy";

        public const string ReviewRecommendation =
            "review_recommendation";

        public const string CreateDraft =
            "create_draft";

        public const string CompleteDetails =
            "complete_details";

        public const string ReviewApproval =
            "review_approval";

        public const string PublishEvent =
            "publish_event";

        public const string Completed =
            "completed";
    }
}
