using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Event
    {
        [JsonProperty("raffle_bundles")]
        public List<RaffleTicketBundle> RaffleBundles { get; set; } = new();
        [JsonProperty("data_fields")]
        public List<DataField> DataFields { get; set; } = new();

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_type")]
        public string EventType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToFriendlyString(StatusStateType.Type.Running);

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("video_url")]
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("event_datetime")]
        public DateTime? EventDateTime { get; set; } = null;

        [JsonProperty("event_end_datetime")]
        public DateTime? EventEndDateTime { get; set; } = null;

        [JsonProperty("drawing_datetime")]
        public DateTime? DrawingDateTime { get; set; } = null;

        [JsonProperty("drawing_level")]
        public string DrawingLevel { get; set; } = OperationLevel.LevelToString(OperationLevel.Level.Event);

        [JsonProperty("location_name")]
        public string LocationName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location")]
        public Address? Location { get; set; } = null;

        [JsonProperty("geo_info")]
        public GeoInfo? GeoInfo { get; set; } = null;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_name")]
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("open")]
        public bool Open { get; set; } = false;

        [JsonProperty("max_capacity")]
        public long MaxCapacity { get; set; } = 0;

        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        [JsonProperty("requires_location")]
        public bool RequiresLocation { get; set; } = true;

        [JsonProperty("do_physically")]
        public bool DoPhysically { get; set; } = false;

        [JsonProperty("recurring_settings")]
        public RecurringSettings? RecurringSettings { get; set; } = null;

        [JsonProperty("has_winner")]
        public bool HasWinner { get; set; } = false;

        [JsonProperty("qrcode_url")]
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tiny_url_code")]
        public string TinyUrlShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("require_additional_info")]
        public bool RequireAdditionalInfo { get; set; } = false;

        // url friendly name
        [JsonProperty("slug")]
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        // code for the class... support UI instead of asking for guuid
        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
