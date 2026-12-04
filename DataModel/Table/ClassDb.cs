using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("Class")]
    public class ClassDb
    {
        // Immutable provenance of the original creation; absent on historical records.
        public string? CreationSource { get; set; }
        public string? SourceRecommendationID { get; set; }
        public string? SourceJourneyID { get; set; }
        public string? CreatedByUserID { get; set; }

        [PrimaryKey]
        public string ClassID { get; set; } = DefaultValue.EMPTY_STRING;

        // status_state
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

        // owner of the event
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // id of the associated campaign
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the associated campaign
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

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

        // date and time of the class 
        public DateTime? ClassStartTime { get; set; } = null;

        // date and time of the class 
        public DateTime? ClassEndTime { get; set; } = null;

        // start date for the class
        public DateTime? StartDate { get; set; } = null;

        public DateTime? EndDate { get; set; } = null;

        // name for the location 
        public string LocationName { get; set; } = DefaultValue.EMPTY_STRING;

        // location of the event -- address
        public Address? Location { get; set; } = null;

        // max capacity for the class
        public long MaxCapacity { get; set; } = 0;

        // price for attending a class 
        public decimal Price { get; set; } = 0;

        public ClassSchedule? Schedule { get; set; } = null;

        // event qrcode url
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // show on white label
        public bool Display { get; set; } = false;

        // tiny url 
        public string TinyUrlShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        // runway 
 
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public string Instructor { get; set; } = DefaultValue.EMPTY_STRING;

        public bool RequireAdditionalInfo { get; set; } = false;

        public bool RequireTransportationService { get; set; } = false;

        public List<string>? TransportationServiceIDs { get; set; } = null;

        // this is the time for notifying admin/staff when there is/are unconfirmed pickup request(s).... inherited from class
        public long TransportationNotificationOffset { get; set; } = 0;

        // staff member id of the person who manages the class
        public string StaffID { get; set; } = DefaultValue.EMPTY_STRING;

        // disclaimer
        public string Disclaimer { get; set; } = DefaultValue.EMPTY_STRING;

        // url friendly name
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        // code for the class... support UI instead of asking for guuid
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
