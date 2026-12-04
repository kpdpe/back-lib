using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class GetMySchedulePaymentsResponse : LambdaResponse
    {
        [JsonProperty("schedule_payments")]
        public List<SchedulePayment> SchedulePayments { get; set; } = new List<SchedulePayment>();
    }
}
