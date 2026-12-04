using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("SponsorshipPurchase")]
    public class SponsorshipPurchaseDb
    {
        public string PackagesJson { get; set; } = "[]";
        public string ParentOrderID { get; set; } = "";
        [PrimaryKey] public string OrderID { get; set; } = "";
        public string TransactionID { get; set; } = "";
        public string OrganizationID { get; set; } = "";
        public string EventID { get; set; } = "";
        public string SponsorshipPackageID { get; set; } = "";
        public string CampaignID { get; set; } = "";
        public string PackageName { get; set; } = "";
        public string PackageDescription { get; set; } = "";
        public string BenefitsJson { get; set; } = "";
        public string Email { get; set; } = "";
        public string PayerAccountID { get; set; } = "";
        public string SponsorJson { get; set; } = "";
        public string RequestHash { get; set; } = "";
        public string Runway { get; set; } = "";
        public string AppName { get; set; } = "";
        public long Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal BaseAmount { get; set; }
        public string CartChannel { get; set; } = "";
        public decimal CartAmount { get; set; }
        public string IncludedRaffleBundlesJson { get; set; } = "[]";
        public long IncludedAdmissions { get; set; }
        public string PaymentState { get; set; } = "processing";
        public string FulfillmentState { get; set; } = "pending";
        public string CompletionKey { get; set; } = "";
        public string CompletionLeaseID { get; set; } = "";
        public long CompletionLeaseUntil { get; set; }
        public bool NotificationSent { get; set; }
        public string ResultJson { get; set; } = "";
        public string PaymentJson { get; set; } = "";
        public string PaymentInfoJson { get; set; } = "";
        public string MetaDataJson { get; set; } = "";
        public string Processor { get; set; } = "";
        public string ProviderOrderID { get; set; } = "";
        public bool InventoryReserved { get; set; } = true;
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}

