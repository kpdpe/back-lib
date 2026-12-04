using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class AuctionItemBid
    {
        [JsonProperty("contact_info")]
        public ContactInfo? ContactInfo { get; set; } = null;

        [JsonProperty("auction_item_id")]
        public string AuctionItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bid_price")]
        public decimal BidPrice { get; set; } = 0;

        [JsonProperty("bid_datetime")]
        public DateTime? BidDateTime { get; set; } = null;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
