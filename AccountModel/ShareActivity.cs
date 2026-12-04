using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class ShareActivity
    {
        [JsonProperty("payer_id")]
        public string PayerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer")]
        public string Payer { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee")]
        public string Payee { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = FormatValue.TwoDigits(0);

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("activity_type")]
        public string ActivityType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("activity_time")]
        public DateTime ActivityTime { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("title")]
        public string Title { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_path")]
        public string ImagePath { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
