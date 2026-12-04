using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    [Alias("Event")]
    public class EventDb
    {
        // Immutable provenance of the original creation; absent on historical records.
        public string? CreationSource { get; set; }
        public string? SourceRecommendationID { get; set; }
        public string? SourceJourneyID { get; set; }
        public string? CreatedByUserID { get; set; }

        public List<RaffleTicketBundle> RaffleBundles { get; set; } = new();
        [PrimaryKey]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        // status_state
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

        // type of event
        public string EventType { get; set; } = DefaultValue.EMPTY_STRING;

        // owner of the event
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // image for the event
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // video for the event
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // event name 
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // short description of the event
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // date and time last updated
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        // start event - date and time 
        public DateTime? EventDateTime { get; set; } = null;

        // end event - date and time 
        public DateTime? EventEndDateTime { get; set; } = null;

        public DateTime? DrawingDateTime { get; set; } = null;

        public string DrawingLevel { get; set; } = OperationLevel.LevelToString(OperationLevel.Level.Event);

        // name for the location 
        public string LocationName { get; set; } = DefaultValue.EMPTY_STRING;

        // location of the event -- address
        public Address? Location { get; set; } = null;

        // geo- info
        public GeoInfo? GeoInfo { get; set; } = null;

        // max capacity for attending events
        public long MaxCapacity { get; set; } = 0;

        // requires location 
        public bool RequiresLocation { get; set; } = true;

        // physical / virtual  
        public bool DoPhysically { get; set; } = false;

        // price for raffling 
        public decimal Price { get; set; } = 0;

        public RecurringSettings? RecurringSettings { get; set; } = null;

        // event qrcode url
        public string QRCodeUrl{ get; set; } = DefaultValue.EMPTY_STRING;

        // show on white label
        public bool Display{ get; set; } = false;

        // tiny url 
        public string TinyUrlShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public bool RequireAdditionalInfo { get; set; } = false;

        // url friendly name
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        // code for the class... support UI instead of asking for guuid
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
