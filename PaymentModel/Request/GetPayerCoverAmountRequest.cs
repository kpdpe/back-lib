using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Payment.Model
{
    public class GetPayerCoverAmountRequest : LambdaRequest
    {
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processor")]
        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        [JsonProperty("transaction_type")]
        public long TransactionType { get; set; } = 0;
    }
}
