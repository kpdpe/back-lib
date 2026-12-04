using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("MyFavorite")]
    public class MyFavoriteDb
    {
        [PrimaryKey]
        public string FavoriteID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string GroupAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string LocationName { get; set; } = DefaultValue.EMPTY_STRING;

        public string PhoneNumber { get; set; } = DefaultValue.EMPTY_STRING;

        public string Address { get; set; } = DefaultValue.EMPTY_STRING;

        public string BusinessType { get; set; } = DefaultValue.EMPTY_STRING;

        public string Url { get; set; } = DefaultValue.EMPTY_STRING;

        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
