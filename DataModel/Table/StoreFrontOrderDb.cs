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
    [Alias("StoreFrontOrder")]
    public class StoreFrontOrderDb
    {
        public long PrintOnDemandRevision { get; set; }
        public List<PrintOnDemandOrder>? PrintOnDemandOrders { get; set; }
        public List<PrintOnDemandFulfillment>? PrintOnDemandFulfillments { get; set; }

        public List<DataFieldItem> AdditionalInfo { get; set; } = new();

        [PrimaryKey]
        public string StoreFrontOrderID { get; set; } = DefaultValue.EMPTY_STRING;

        public string StoreFrontOrderNumber { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Ordered);

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime FilledDate { get; set; } = DefaultValue.UtcNow();

        public decimal TotalAmount { get; set; } = 0;

        public decimal TipAmount { get; set; } = 0;

        public decimal PayerCoverAmount { get; set; } = 0;

        public decimal TaxAmount { get; set; } = 0;

        public decimal ShippingAmount { get; set; } = 0;

        public NamedAddress? Address { get; set; } = null;

        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public string xReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Development);

        public string AppName { get; set; } = AppNames.NameToString(AppNames.Name.GiveAnywhere);

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public decimal DiscountAmount { get; set; } = 0;

        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = new List<AppliedPromoCode>();

        public string TrackingNumber { get; set; } = DefaultValue.EMPTY_STRING;

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        public bool RequireShippingAddress { get; set; } = true;
    }
}
