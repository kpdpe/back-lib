using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("AuctionItemBid")]
    public class AuctionItemBidDb
    {
        [PrimaryKey]
        public string AuctionItemBidID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AuctionItemID { get; set; } = DefaultValue.EMPTY_STRING;

        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        public ContactInfo? ContactInfo { get; set; } = null;

        public DateTime BidDateTime { get; set; } = DateTime.UtcNow;

        public decimal BidPrice { get; set; } = 0;

        public string StatusState { get; set; } = TransactionStatus.StatusToString(TransactionStatus.Status.PlacedBid);

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
