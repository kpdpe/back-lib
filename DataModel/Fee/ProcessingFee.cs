using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ProcessingFee
    {
        [JsonProperty("processor")]
        public string Processor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("method")]
        public string Method { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fee_structure")]
        public FeeStructure? FeeStructure { get; set; } = null;

        [JsonProperty("fee_amount")]
        public decimal FeeAmount { get; set; } = 0;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("note")]
        public string Note { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
