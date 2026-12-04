using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("RaffleTicket")]
    public class RaffleTicketDb
    {
        [PrimaryKey]
        public string RaffleTicketID { get; set; } = DefaultValue.EMPTY_STRING;

        // unique ticket number 
        public string TicketNumber { get; set; } = DefaultValue.EMPTY_STRING;

        // event id 
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        // prize id 
        public string PrizeID { get; set; } = DefaultValue.EMPTY_STRING;

        // order id
        public string OrderID { get; set; } = DefaultValue.EMPTY_STRING;

        // ticket price 
        public decimal Price { get; set; } = 0;

        // status of the ticket 
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.New);

        // creation date
        public DateTime PurchaseDate { get; set; } = DefaultValue.UtcNow();

        // buyer's contact info 
        public string ContactInfo { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public DiscountCategoryItem? PromoDiscount { get; set; } = null;

        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
