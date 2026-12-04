using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class JourneyStatus
    {
        public const string Active =
            "active";

        public const string WaitingForUser =
            "waiting_for_user";

        public const string WaitingForApproval =
            "waiting_for_approval";

        public const string Executing =
            "executing";

        public const string Completed =
            "completed";

        public const string Cancelled =
            "cancelled";

        public const string Paused =
            "paused";

        public const string Failed =
            "failed";

        public const string Published =
            "published";

        public const string ModifyingRecommendation =
            "modifying_recommendation";

        public const string ReviewingDraft =
            "reviewing_draft";

        public const string EditingDraft =
            "editing_draft";

        public const string WaitingForDraftChanges =
            "waiting_for_draft_changes";

        public const string WaitingForRecommendationChanges =
            "waiting_for_recommendation_changes";

        public const string Incomplete =
            "incomplete";

    }
}
