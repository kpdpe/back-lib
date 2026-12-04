using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("TextMessageBatch")]
    public class TextMessageBatchDb
    {

        public string AppName { get; set; } = "";
        public string Runway { get; set; } = "";
        public string TextMessageCampaignID { get; set; } = "";
        public int SendingCount { get; set; }
        public int DeliveryFailedCount { get; set; }

        [PrimaryKey]
        public string BatchID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string OwnerAccountID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string Status { get; set; } =
            TextMessageStatus.Created;

        public RecipientSummary? RecipientSummary { get; set; }
        public DateTime? ScheduledAtUtc { get; set; }
        public int ScheduledCount { get; set; }
        public int DeliveredCount { get; set; }
        public int CanceledCount { get; set; }

        public int RequestedCount { get; set; }

        public int QueuedCount { get; set; }

        public int SentCount { get; set; }

        public int FailedCount { get; set; }

        public DateTime CreateDate { get; set; } =
            DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } =
            DefaultValue.UtcNow();
    }
}
