using Amazon.Runtime.Internal.Transform;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ProcessorFee
    {
        [JsonProperty("fees")]
        public Dictionary<string, FeeStructure>?  Fees{ get; set; } = null;

        [JsonProperty("dispute_fee")]
        public decimal DisputeFee { get; set; } = 15m;

        [JsonProperty("contest_dispute_threshold")]
        public decimal ContestDisputeThreshold { get; set; } = 30m;

    }
}
