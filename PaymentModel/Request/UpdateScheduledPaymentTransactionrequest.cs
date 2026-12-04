using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Payment.Model;

namespace ScanPay.Payment.Model
{
    public class UpdateScheduledPaymentTransactionrequest: LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("schedule_payment_transaction_id")]
        public string SchedulePaymentTransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("schedule_payment_transaction")]
        public SchedulePaymentTransaction SchedulePaymentTransaction { get; set; } = null;
    }
}
