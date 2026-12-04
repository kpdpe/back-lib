using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Processor.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Payment.Model
{
    public class AddExternalContributionRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // whicH campaign
        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // source of the external contribution
        [JsonProperty("source")]
        public string Source { get; set; } = DefaultValue.EMPTY_STRING;

        // amount
        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        // name of the giver
        [JsonProperty("giver_name")]
        public string GiverName { get; set; } = DefaultValue.EMPTY_STRING;

        // email of the giver
        [JsonProperty("giver_email")]
        public string GiverEmail { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
