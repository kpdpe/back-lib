using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.CRM.Model
{
    public class GetPledgePaymentsResponse : LambdaResponse
    {
        [JsonProperty("pledge_payments")]
        public List<PledgePayment> Payments { get; set; } = new List<PledgePayment>();

        [JsonProperty("balance")]
        public decimal Balance { get; set; } = 0;

        [JsonProperty("ytd")]
        public decimal YTD { get; set; } = 0;

        [JsonProperty("due_date")]
        public string DueDate { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
