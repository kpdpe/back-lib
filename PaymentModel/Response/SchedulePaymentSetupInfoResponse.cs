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
    public class SchedulePaymentSetupInfoResponse : LambdaResponse
    {
        [JsonProperty("recurring_frequencies")]
        public List<string> RecurringFrequencies { get; set; } = RecurringFrequency.AvailableUserFriendlyFrequencies();
    }
}
