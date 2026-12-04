using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Class.Model
{
    public class UpdateSignupOrderRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("order_id")]
        public string OrderID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("order")]
        public SignupOrder Order { get; set; } = null;
    }
}
