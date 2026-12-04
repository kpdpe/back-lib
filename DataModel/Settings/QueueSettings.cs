using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.DataModel.Model
{
    public class QueueSettings
    {
        [JsonProperty("base_queue_url")]
        public string BaseQueueUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("paid_receipt_handling")]
        public string PaidReceiptHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("paid_cart_handling")]
        public string PaidCartHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("enroll_rewards_handling")]
        public string EnrollRewardsHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("enroll_loyalty_handling")]
        public string EnrollLoyaltyHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("push_notification_handling")]
        public string PushNotificationHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("send_email_handling")]
        public string SendEmailHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("text_message_handling")]
        public string TextMessageHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message_handling")]
        public string MessageHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("upload_receipt_image_handling")]
        public string UploadReceiptImageHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("upload_receipt_text_handling")]
        public string UploadReceiptTextHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("update_receipt_handling")]
        public string UpdateReceiptHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("table_request_handling")]
        public string TableRequestHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("buy_giftcard_handling")]
        public string BuyGiftCardHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("donated_handling")]
        public string DonatedHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("gave_handling")]
        public string GaveHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("paid_bill_handling")]
        public string PaidBillHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("buy_reloadablecard_handling")]
        public string BuyReloadableCardHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("deploy_build_handling")]
        public string DeployBuildHandling { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processing")]
        public string Processing { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("process_account")]
        public string ProcessAccount { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("process_notification")]
        public string ProcessNotification { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("process_payment")]
        public string ProcessPayment { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("process_crm")]
        public string ProcessCRM { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
