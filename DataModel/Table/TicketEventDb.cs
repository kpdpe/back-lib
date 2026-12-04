using ScanPay.DataModel.Model.Data;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    [Alias("TicketEvent")]
    public class TicketEventDb
    {
        [PrimaryKey]
        public string TicketEventID { get; set; } = DefaultValue.EMPTY_STRING;

        // status_state
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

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

        public DateTime EventDateTime { get; set; } = DateTime.MinValue;

        // name for the location 
        public string LocationName { get; set; } = DefaultValue.EMPTY_STRING;

        // location of the event -- address
        public Address Location { get; set; } = new Address();

        // long/lat of the location -- data for a map
        public double Latitude { get; set; } = 0.0;

        public double Longitude { get; set; } = 0.0;

        // geo-code 
        public string GeoCode { get; set; } = DefaultValue.EMPTY_STRING;

        // max capacity
        public long MaxCapacity { get; set; } = 0;
    }
}
