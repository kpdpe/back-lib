using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Processor.Model
{
    public class GetOnboardingUrlRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("return_origin")]
        public string ReturnOrigin { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_type")]
        public string AccountType { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
