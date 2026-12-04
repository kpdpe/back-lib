using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("VideoLink")]
    public class VideoLinkDb
    {
        [PrimaryKey]
        public string VideoLinkID { get; set; } = DefaultValue.EMPTY_STRING;

        // global index
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // bulletin, tutorial, campaign, 
        public string VideoType { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
