using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Payment.Model
{
    public class DeleteSchedulePaymentRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("schedule_type")]
        public string ScheduleType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("schedule_payment_id")]
        public string SchedulePaymentID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
