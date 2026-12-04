using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("RafflePrize")]
    public class RafflePrizeDb
    {
        [PrimaryKey]
        public string RafflePrizeID { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the prize
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // value of the prize
        public decimal PrizeValue { get; set; } = 0;

        // donated by 
        public string SponsoredBy { get; set; } = DefaultValue.EMPTY_STRING;

        // image url 
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // video url 
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // description for the prize
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // disclaimer
        public string Disclaimer { get; set; } = DefaultValue.EMPTY_STRING;

        // how many of the same items 
        public long Quantity { get; set; } = 1;

        // remaining
        public long AvailableQuantity { get; set; } = 1;

        // which event
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        // which account
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // status for the prize
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Open);

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
