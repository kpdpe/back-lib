using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("RaffleTicketOrder")]
    public class RaffleTicketOrderDb
    {
        public string Email { get; set; } = "";
        public List<DataFieldItem> AdditionalInfo { get; set; } = new();

        [PrimaryKey]
        public string TicketOrderID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TicketOrderNumber { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Ordered);

        // create date
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        // total amount for the order
        public decimal TotalAmount { get; set; } = 0;

        // tip amount
        public decimal TipAmount { get; set; } = 0;

        // tip amount
        public decimal PayerCoverAmount { get; set; } = 0;

        // tax amount
        public decimal TaxAmount { get; set; } = 0;
  
        // transaction id
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        // ref
        public string xReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        // user friendly unique order number
        public string OrderNumber { get; set; } = DefaultValue.EMPTY_STRING;

        // payer contact info
        public ContactInfo? ContactInfo { get; set; } = null;

        // # of tickets
        public long NumberOfTickets { get; set; } = 0;

        public List<RaffleEventTicket> EventTickets { get; set; } = new List<RaffleEventTicket>();

        public SponsorshipCheckout? SponsorshipCheckout { get; set; } = null;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = new List<AppliedPromoCode>();

        public decimal DiscountAmount { get; set; } = 0;

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
