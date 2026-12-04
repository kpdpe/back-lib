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
    public class UpdateAuctionItemRequest : LambdaRequest
    {
        // which account
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("auction_item_id")]
        public string AuctionItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("auction_item")]
        public AuctionItem AuctionItem { get; set; } = null;
    }
}
