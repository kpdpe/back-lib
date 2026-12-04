using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ScanPay.Subscription.Model
{
    public class CancelAddOnItemResponse: LambdaResponse
    {
        [JsonProperty("payment_id")]
        public string PaymentID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
