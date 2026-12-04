using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class UpdateSchedulePaymentRequest: LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string SchedulePaymentType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("schedule_payment_id")]
        public string SchedulePaymentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("schedule_payment")]
        public SchedulePayment SchedulePayment { get; set; } = null;
    }
}
