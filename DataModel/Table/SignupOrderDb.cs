using Enyim.Caching.Memcached.Protocol.Text;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("SignupOrder")]
    public class SignupOrderDb
    {
        [PrimaryKey]
        public string SignupOrderID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal TotalAmount { get; set; } = 0M;

        public decimal TaxAmount { get; set; } = 0M;

        public decimal DiscountAmount { get; set; } = 0M;

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
       
        public List<AppliedPromoCode>? AppliedPromoCodes { get; set; } = null;

        public string OrderNumber { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Ordered);

        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public string xReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        // set once the Complete Order Email (GIVE-2980) has been sent, so each
        // person receives just one reminder
        public bool CompleteOrderEmailSent { get; set; } = false;

        public DateTime? CompleteOrderEmailSentDate { get; set; } = null;


    }
}
