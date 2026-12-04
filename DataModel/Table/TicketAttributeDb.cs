using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("TicketAttribute")]
    public class TicketAttributeDb
    {
        [PrimaryKey]
        public string TicketAttributeID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization owner of the defined attribute
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the attribute: t-shirt size, hat size, etc.
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // detail description if provided
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        // last updated
        public DateTime LastUpdate { get; set; } = DateTime.MinValue;

        // label for the ticket type = General Admission(GA), Early Bird(EB), Table (#/ID), ...,etc 
        public string Label { get; set; } = DefaultValue.EMPTY_STRING;

        // how many on hand -- MaxValue = not tracking
        public long MaxCapacity { get; set; } = 0;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
