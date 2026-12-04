using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    // defined attributes that can be reuse by an item.  Each store front item can select an attribute and make a cpoy
    // in storefrontitem to use
    [Alias("StoreFrontItemAttribute")]
    public class StoreFrontItemAttributeDb
    {
        [PrimaryKey]
        public string StoreFrontItemAttributeID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization owner of the defined attribute
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the attribute: t-shirt size, hat size, etc.
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // detail description if provided
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        // last updated
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        public long NumberOnHand { get; set; } = 0;

        // list of attribute fields:  XS, S, M,...,etc
        public List<StoreFrontItemAttributeField> Fields { get; set; } = new List<StoreFrontItemAttributeField>();

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
