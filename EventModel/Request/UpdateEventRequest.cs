using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Event.Model
{
    public class UpdateEventRequest : LambdaRequest
    {
        [JsonProperty("raffle_bundles")]
        public List<RaffleTicketBundle> RaffleBundles { get; set; } = null;
        [JsonProperty("data_field_changes")]
        public DataFieldChange DataFieldChanges { get; set; }

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("base64_image")]
        public string base64Image { get; set; } = DefaultValue.EMPTY_STRING;

        // ai generated image uri
        [JsonProperty("image_uri")]
        public string ImageUri { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("video_url")]
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_datetime")]
        public DateTime EventDateTime { get; set; } = DateTime.MinValue;

        [JsonProperty("event_end_datetime")]
        public DateTime? EventEndDateTime { get; set; } = null;

        [JsonProperty("location_name")]
        public string LocationName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location")]
        public Address Location { get; set; } = null;

        [JsonProperty("open")]
        public bool Open { get; set; } = false;

        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DateTime.MinValue;

        // owner of the event
        [JsonProperty("event_type")]
        public string EventType { get; set; } = DefaultValue.EMPTY_STRING;

        // support for raffle ticket price
        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        // support for virtual services
        [JsonProperty("requires_location")]
        public bool RequiresLocation { get; set; } = true;

        // support for physical raffle drawing -- true -> requires drawing / false - virtual drawing
        [JsonProperty("do_physically")]
        public bool DoPhysically { get; set; } = true;

        // support for virtual services
        [JsonProperty("drawing_datetime")]
        public DateTime DrawingDateTime { get; set; } = DateTime.MinValue;

        [JsonProperty("drawing_level")]
        public string DrawingLevel { get; set; } = OperationLevel.LevelToString(OperationLevel.Level.Event);

        [JsonProperty("recurring_settings")]
        public RecurringSettings RecurringSettings { get; set; } = null;

        [JsonProperty("delete_image")]
        public bool DeleteImage { get; set; } = false;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("require_additional_info")]
        public bool RequireAdditionalInfo { get; set; } = false;





    }
}
