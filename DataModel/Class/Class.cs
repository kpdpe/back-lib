using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Class
    {
        [JsonProperty("creation_source")]
        public string? CreationSource { get; set; }
        [JsonProperty("source_recommendation_id")]
        public string? SourceRecommendationID { get; set; }
        [JsonProperty("source_journey_id")]
        public string? SourceJourneyID { get; set; }

        [JsonProperty("class_id")]
        public string ClassID { get; set; } = DefaultValue.EMPTY_STRING;

        // status_state
        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

        // owner of the event
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_name")]
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        // image for the event
        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // ai generated image uri
        [JsonProperty("image_uri")]
        public string ImageUri { get; set; } = DefaultValue.EMPTY_STRING;

        // video for the event
        [JsonProperty("video_url")]
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // event name 
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // short description of the event
        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // date and time last updated
        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        // date and time of the class 
        [JsonProperty("class_start_time")]
        public DateTime? ClassStartTime { get; set; } = null;

        // date and time of the class 
        [JsonProperty("class_end_time")]
        public DateTime? ClassEndTime { get; set; } = null;

        // start date for the class
        [JsonProperty("start_date")]
        public DateTime? StartDate { get; set; } = null;

        [JsonProperty("end_date")]
        public DateTime? EndDate { get; set; } = null;

        // name for the location 
        [JsonProperty("location_name")]
        public string LocationName { get; set; } = DefaultValue.EMPTY_STRING;

        // location of the event -- address
        [JsonProperty("location")]
        public Address? Location { get; set; } = null;

        // max capacity for the class
        [JsonProperty("max_capacity")]
        public long MaxCapacity { get; set; } = 1;

        // price for attending a class 
        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        [JsonProperty("schedule")]
        public ClassSchedule? Schedule { get; set; } = null;

        // event qrcode url
        [JsonProperty("qrcode_url")]
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // show on white label
        [JsonProperty("display")]
        public bool Display { get; set; } = false;

        // tiny url 
        [JsonProperty("tiny_url_short_code")]
        public string TinyUrlShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("open")]
        public bool Open { get; set; } = false;

        [JsonProperty("delete_image")]
        public bool DeleteImage { get; set; } = false;

        [JsonProperty("base64_image")]
        public string base64Image { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("instructor")]
        public string Instructor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("require_additional_info")]
        public bool RequireAdditionalInfo { get; set; } = false;

        [JsonProperty("require_transportation_service")]
        public bool RequireTransportationService { get; set; } = false;

        [JsonProperty("transportation_service_ids")]
        public List<string> TransportationServiceIDs { get; set; } = new List<string>();

        // this is the time for notifying admin/staff when there is/are unconfirmed pickup request(s)....
        // offset in minutes -> negative before / positive after
        [JsonProperty("transportation_notification_offset")]
        public long TransportationNotificationOffset { get; set; } = 0;

        [JsonProperty("staff_id")]
        public string StaffID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("disclaimer")]
        public string Disclaimer { get; set; } = DefaultValue.EMPTY_STRING;

        // url friendly name
        [JsonProperty("slug")]
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        // code for the class... support UI instead of asking for guuid
        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
