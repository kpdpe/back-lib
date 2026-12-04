using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("AuctionItem")]
    public class AuctionItemDb
    {
        [PrimaryKey]
        public string AuctionItemID { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the prize
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // description
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // category
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        // seller 
        public string SellBy { get; set; } = DefaultValue.EMPTY_STRING;

        // image url 
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // video url 
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // condition 
        public string Condition { get; set; } = DefaultValue.EMPTY_STRING;

        // terms 
        public string Terms { get; set; } = DefaultValue.EMPTY_STRING;

        // starting bid price
        public decimal StartBidPrice { get; set; } = 0;

        // current bid price
        public decimal CurrentBidPrice { get; set; } = 0;

        // bid icrement 
        public decimal BidIncrement { get; set; } = 1;

        // reserve price
        public decimal ReservePrice { get; set; } = 0;

        // start date and time of the auction
        public DateTime? StartDateTime { get; set; } = null;

        // end date and time of the auction
        public DateTime? EndDateTime { get; set; } = null;

        // created time stamp of the item
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        // event
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        // account id - organization id
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // status for the item
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Open);

        // closed reason -- why: no bids, reserve not met,...,etc. 
        public string ClosedReason { get; set; } = DefaultValue.EMPTY_STRING;

        // winner info
        public ContactInfo? WinnerContactInfo { get; set; } = null;

        public decimal WinningPrice { get; set; } = 0;

        // silent auction
        public bool IsSilent { get; set; } = false;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public decimal EstimatedValue { get; set; } = 0;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
