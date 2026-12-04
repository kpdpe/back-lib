using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("TextMessage")]
    public class TextMessageDb
    {

        public string AccountScopeKey { get; set; } = "";
        public string BatchScopeKey { get; set; } = "";
        public string CampaignScopeKey { get; set; } = "";
        public string DispatchScopeKey { get; set; } = "";
        public string ProviderScopeKey { get; set; } = "";
        public string TextMessageCampaignID { get; set; } = "";
        public string ResourceID { get; set; } = "";
        public string ResourceType { get; set; } = "";
        public string DestinationUrl { get; set; } = "";
        public string DispatchOriginStatus { get; set; } = "";
        public string DeliveryStatus { get; set; } = "";
        public string LastProviderEventID { get; set; } = "";
        public DateTime? LastProviderEventAtUtc { get; set; }
        public decimal? ActualCost { get; set; }
        public string CostCurrency { get; set; } = "";
        public int? ActualSegmentCount { get; set; }

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [PrimaryKey]
        public string MessageID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string OwnerAccountID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string ContactID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string BatchID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string CountryCode { get; set; } = "US";

        public string ToPhoneNumber { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string FromPhoneNumber { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string Body { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string Direction { get; set; } =
            TextMessageDirection.Outbound;

        public string Status { get; set; } =
            TextMessageStatus.Created;

        public string Provider { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string ProviderMessageID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string ErrorCode { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string ErrorMessage { get; set; } =
            DefaultValue.EMPTY_STRING;

        public int SegmentCount { get; set; }

        public decimal Cost { get; set; }

        public DateTime? ScheduledAtUtc { get; set; }

        public DateTime? SentAtUtc { get; set; }

        public DateTime? DeliveredAtUtc { get; set; }

        public DateTime? FailedAtUtc { get; set; }

        public DateTime CreateDate { get; set; } =
            DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } =
            DefaultValue.UtcNow();
    }
}
