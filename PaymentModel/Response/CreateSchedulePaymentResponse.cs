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
    public class CreateSchedulePaymentResponse : LambdaResponse
    {
        [JsonProperty("schedule_payment_id")]

        public string SchedulePaymentID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
