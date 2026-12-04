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
    public class GetEnrolledSessionsRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // classes to signup 
        [JsonProperty("class_id")]
        public string ClassID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
