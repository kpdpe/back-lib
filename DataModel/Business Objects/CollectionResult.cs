using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class CollectionResult
    {
        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0M;

        [JsonProperty("gift_count")]
        public long GiftCount { get; set; } = 0;
    }
}
