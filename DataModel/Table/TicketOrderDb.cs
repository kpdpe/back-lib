using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("TicketOrder")]
    public class TicketOrderDb
    {
        [PrimaryKey]
        public string TicketOrderID { get; set; } = DefaultValue.EMPTY_STRING;

        public SponsorshipCheckout? SponsorshipCheckout { get; set; } = null;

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

        // payer cover amount
        public decimal PayerCoverAmount { get; set; } = 0;

        // tax amount
        public decimal TaxAmount { get; set; } = 0;

        // email
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        // transaction id
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        // ref
        public string xReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        // user friendly unique order number
        public string OrderNumber { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = new List<AppliedPromoCode>();
    
        // discount amount
        public decimal DiscountAmount { get; set; } = 0;

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        public List<DataFieldItem> AdditionalInfo { get; set; } = new();

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
