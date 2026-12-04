using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.Event.Model
{
    public class CreateEventRequest : LambdaRequest
    {
        [JsonProperty("creation_source")]
        public string? CreationSource { get; set; }
        [JsonProperty("source_recommendation_id")]
        public string? SourceRecommendationID { get; set; }
        [JsonProperty("source_journey_id")]
        public string? SourceJourneyID { get; set; }

        [JsonProperty("raffle_bundles")]
        public List<RaffleTicketBundle> RaffleBundles { get; set; } = null;
        [JsonProperty("require_additional_info")]
        public bool RequireAdditionalInfo { get; set; } = false;

        // owner of the event
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the event
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // description
        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // image for the event
        [JsonProperty("base64_image")]
        public string base64Image { get; set; } = DefaultValue.EMPTY_STRING;

        // image url for the event
        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // ai generated image uri
        [JsonProperty("image_uri")]
        public string ImageUri { get; set; } = DefaultValue.EMPTY_STRING;


        // video url for the event
        [JsonProperty("video_url")]
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // event date time
        [JsonProperty("event_datetime")]
        public DateTime? EventDateTime { get; set; } = null;

        // recurring frequency is set.  end datetime terminates recurring. 
        [JsonProperty("event_end_datetime")]
        public DateTime? EventEndDateTime { get; set; } = null;

        // name of the event
        [JsonProperty("location_name")]
        public string LocationName { get; set; } = DefaultValue.EMPTY_STRING;

        // event location 
        [JsonProperty("location")]
        public Address Location { get; set; } = new Address();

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
        public DateTime? DrawingDateTime { get; set; } = null;

        // support for differentiating raffle drawing - event or prize level
        [JsonProperty("drawing_level")]
        public string DrawingLevel { get; set; } = OperationLevel.LevelToString(OperationLevel.Level.Event);

        // recurring setting
        [JsonProperty("recurring_settings")]
        public RecurringSettings RecurringSettings { get; set; } = null;

        // open
        [JsonProperty("open")]
        public bool Open { get; set; } = false;
    }
}
