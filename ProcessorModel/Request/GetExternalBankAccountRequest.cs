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
    public class GetExternalBankAccountsRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; }

        [JsonProperty("processor")]
        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

    }

}
