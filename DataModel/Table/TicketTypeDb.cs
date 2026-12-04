using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    [Alias("TicketType")]
    public class TicketTypeDb
    {
        [PrimaryKey]
        public string TicketTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization id that owns the ticket type
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // ticket event id that owns the ticket type
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        // max capacity / total available - ie table of 10 -> capacity = 10
        public long MaxCapacity { get; set; } = 0;
       
        // max allowed per purchased
        public long MaxAllowed { get; set; } = 0;

        // min allowed per purchased
        public long MinAllowed { get; set; } = 1;
        
        // amount for the tickets
        public decimal Price { get; set; } = 0;

        public string AdmissionFormat { get; set; } = "General Admission";

        public int AdmissionsPerTicket { get; set; } = 1;

        // how many on hand -- remaining
        public long NumberOnHand { get; set; } = 0;

        // default to General Admission - GA
        // associated ticket attribute -- each ticket type MUST have exactly 1 associated attribue. 
        // details of ticket will come from the associated attribute: name, label, description,...,etc. 
        public string TicketAttributeID { get; set; } = "00000000-0000-0000-0000-000000000000";

        // how many available
        public bool Available { get; set; } = true;

        // contains difference pricing for population categpry
        public bool HasPriceCategories { get; set; } = false;

        // a list of priced ategories
        public List<TicketPriceCategory> PriceCategories { get; set; } = new List<TicketPriceCategory>();

        // requires additional information
        public bool RequireAdditionalInfo { get; set; } = false;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}