using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("WebhookEvent")]
    public class WebhookEventDb
    {
        [PrimaryKey]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string EventType { get; set; } = Model.WebhookEventType.TypeToString(Model.WebhookEventType.Type.NA);

        public string APIVersion { get; set; } = Model.APIVersion.VersionToString(Model.APIVersion.Version.One);

        public string Data { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime? DeliveredTime { get; set; } = null;

        public string DeliveryStatus { get; set; } = WebhookEventDeliveryStatus.StatusToString(WebhookEventDeliveryStatus.Status.NA);

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
