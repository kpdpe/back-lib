using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class RafflePrize
    {
        [JsonProperty("raffle_prize_id")]
        public string RafflePrizeID { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the prize
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // value of the prize
        [JsonProperty("prize_value")]
        public decimal PrizeValue { get; set; } = 0;

        // donated by 
        [JsonProperty("sponsored_by")]
        public string SponsoredBy { get; set; } = DefaultValue.EMPTY_STRING;

        // image url 
        [JsonProperty("image_uri")]
        public string ImageUri { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // image  
        [JsonProperty("image")]
        public string base64Image { get; set; } = DefaultValue.EMPTY_STRING;

        // description for the prize
        // image url 
        [JsonProperty("video_url")]
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // disclaimer
        [JsonProperty("disclaimer")]
        public string Disclaimer { get; set; } = DefaultValue.EMPTY_STRING;

        // how many of the same items 
        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 1;

        [JsonProperty("available_quantity")]
        public long AvailableQuantity { get; set; } = 1;

        // event id
        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        // account id
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tickets")]
        public List<RaffleTicket>? Tickets { get; set; } = null;
    }
}
