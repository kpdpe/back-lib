using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("TrackingCode")]
    public class TrackingCodeDb
    {
        [PrimaryKey]
        public string TrackingCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        // camapign id that owns the ticket type
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // account id that owns the ticket type
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // tracking code 
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        // description 
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // Label 
        public string Label { get; set; } = DefaultValue.EMPTY_STRING;

        // date created
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
