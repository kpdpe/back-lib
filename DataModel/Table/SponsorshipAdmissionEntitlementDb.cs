using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("SponsorshipAdmissionEntitlement")]
    public class SponsorshipAdmissionEntitlementDb
    {
        [PrimaryKey] public string OrderID { get; set; } = "";
        public string OrganizationID { get; set; } = "";
        public string EventID { get; set; } = "";
        public string SponsorshipPackageID { get; set; } = "";
        public string TransactionID { get; set; } = "";
        public string Email { get; set; } = "";
        public long IncludedAdmissions { get; set; }
        public long AdmissionsClaimed { get; set; }
        public string Status { get; set; } = "active";
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
    }
}

