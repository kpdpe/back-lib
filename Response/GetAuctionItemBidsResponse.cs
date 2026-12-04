using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Auction.Model
{
    public class GetAuctionItemBidsResponse : LambdaResponse
    {
        [JsonProperty("bids")]
        public List<AuctionItemBid> MostRecentBids { get; set; } = new List<AuctionItemBid>();

        [JsonProperty("total_bids")]
        public long TotalBids { get; set; } = 0;

        [JsonProperty("highest_bid_amount")]
        public decimal HighestBidAmount { get; set; } = 0;
    }
}
