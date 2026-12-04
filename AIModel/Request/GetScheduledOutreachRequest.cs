using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public class GetScheduledOutreachRequest :
        LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;
    }

}
