using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("TicketPriceCategory")]
    public class TicketPriceCategoryDb
    {
        [PrimaryKey]
        public string PriceCategoryID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization owner of the defined attribute
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the attribute: t-shirt size, hat size, etc.
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // detail description if provided
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal Price { get; set; } = 0;

        // creation date
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        // last updated
        public DateTime LastUpdate { get; set; } = DateTime.MinValue;

        public long ReferenceCount { get; set; } = 0;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
