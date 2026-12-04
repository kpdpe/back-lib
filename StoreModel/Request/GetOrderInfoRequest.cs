using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Store.Model
{
    public class GetOrderInfoRequest : LambdaRequest
    {
        [JsonProperty("order_id")]
        public string OrderID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
