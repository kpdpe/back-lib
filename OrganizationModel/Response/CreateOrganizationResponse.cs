using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Organization.Model
{
    public class CreateOrganizationResponse : LambdaResponse
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("onboarding_url")]
        public string OnboardingUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("queue_processing")]
        public bool QueueProcessing { get; set; } = true;
    }
}
