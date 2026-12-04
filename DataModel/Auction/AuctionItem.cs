using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class AuctionItem
    {
        [JsonProperty("auction_item_id")]
        public string AuctionItemID { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the prize
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // description
        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // category
        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        // seller 
        [JsonProperty("sellby")]
        public string SellBy { get; set; } = DefaultValue.EMPTY_STRING;

        // base 64 image string
        [JsonProperty("image")]
        public string Image { get; set; } = DefaultValue.EMPTY_STRING;

        // image url 
        [JsonProperty("image_uri")]
        public string ImageUri { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // video url 
        [JsonProperty("video_url")]
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // condition 
        [JsonProperty("condition")]
        public string Condition { get; set; } = DefaultValue.EMPTY_STRING;

        // terms 
        [JsonProperty("terms")]
        public string Terms { get; set; } = DefaultValue.EMPTY_STRING;

        // starting bid price
        [JsonProperty("start_price")]
        public decimal StartBidPrice { get; set; } = 0;

        // current bid price
        [JsonProperty("current_price")]
        public decimal CurrentBidPrice { get; set; } = 0;

        // bid icrement 
        [JsonProperty("increment_price")]
        public decimal BidIncrement { get; set; } = 1;

        // reserve price
        [JsonProperty("reserve_price")]
        public decimal ReservePrice { get; set; } = 0;

        // start date and time of the auction
        [JsonProperty("start_datetime")]
        public DateTime? StartDateTime = null;

        // end date and time of the auction
        [JsonProperty("end_datetime")]
        public DateTime? EndDateTime = null;

        [JsonProperty("status_state")]
        public string StatusState = DefaultValue.EMPTY_STRING;

        [JsonProperty("closed_reason")]
        public string ClosedReason = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        // account id - organization id
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("silent")]
        public bool IsSilent { get; set; } = false;

        [JsonProperty("winner_contact_info")]
        public ContactInfo? WinnerContactInfo { get; set; } = null;

        [JsonProperty("winning_price")]
        public decimal WinningPrice { get; set; } = 0;

        [JsonProperty("estimated_value")]
        public decimal EstimatedValue { get; set; } = -1;

    }
}
