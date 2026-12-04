using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("TicketOrderItem")]
    public class TicketOrderItemDb
    {
        [PrimaryKey]
        public string TicketOrderItemID { get; set; } = DefaultValue.EMPTY_STRING;

        // id of the order
        public string TicketOrderID { get; set; } = DefaultValue.EMPTY_STRING;

        // id of the event
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        // how many tickets
        public long Quantity { get; set; } = 0;

        // price per ticket
        public decimal Price { get; set; } = 0;

        public int AdmissionsPerTicket { get; set; } = 1;

        // amount for the tickets
        public decimal Amount { get; set; } = 0;

        // type of tickets booked
        public string TicketTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // Notes
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        // status of the order ticket
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

        // price category
        public TicketPriceCategory? PriceCategory{ get; set; } = null;

        // date of purchase
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;

        // ticket status - the status of each ticket in the quantity 
        public Dictionary<long, EventTicket> EventTickets { get; set; } = new Dictionary<long, EventTicket>();

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public DiscountCategoryItem? PromoDiscount { get; set; } = null;

        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        public List<DataFieldItem> AdditionalInfo { get; set; } = new();

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
