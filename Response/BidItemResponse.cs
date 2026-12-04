using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Auction.Model
{
    public class BidItemResponse
    {
        [JsonProperty("status")]
        public string Status { get; set; } = TransactionStatus.StatusToString(TransactionStatus.Status.Success);
    }
}
