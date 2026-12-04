using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("Conversation")]
    public class ConversationDb
    {
        [PrimaryKey]
        public string ConversationID { get; set; } = "";

        public string AccountID { get; set; } = "";

        public List<ChatMessage> RecentMessages { get; set; } = new();

        public string Title { get; set; } = "";

        public string Summary { get; set; } = "";

        public long TtlEpochSeconds { get; set; } = 0;

        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public long LastUpdateEpochMs { get; set; } = 0;

        public string ChatType { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAtUtc { get; set; }

        public string LastResponseID { get; set; } = "";

        public string LastCollectionTool { get; set; } = "";

        public string ActiveJourneyInstanceID { get; set; } = "";

        public string ActiveJourneyType { get; set; } = "";

        // Current workflow location: discovery, recommend_strategy,
        // create_draft, review_approval, completed
        public string JourneyStage { get; set; } = DefaultValue.EMPTY_STRING;

        // Current workflow status: active, waiting_for_user,
        // waiting_for_approval, processing, completed, failed
        public string JourneyStatus { get; set; } = DefaultValue.EMPTY_STRING;

        // incomplete or completed
        public string JourneyCompletionState { get; set; } = "incomplete";

        // Last journey action successfully completed
        public string LastCompletedJourneyAction { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime? JourneyCompletedAtUtc { get; set; }

        public string LastJourneyInstanceID { get; set; } = DefaultValue.EMPTY_STRING;

        public string LastJourneyType { get; set; } = DefaultValue.EMPTY_STRING;

        public string LastJourneyStage { get; set; } = DefaultValue.EMPTY_STRING;

        public string Channel { get; set; } = DefaultValue.EMPTY_STRING;


        public string LastJourneyStatus { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
