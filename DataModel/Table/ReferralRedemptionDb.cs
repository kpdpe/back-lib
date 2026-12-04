using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("ReferralRedemption")]
    public class ReferralRedemptionDb
    {
        [PrimaryKey]
        public string RedemptionID { get; set; } = "";

        public string ReferrerAccountID { get; set; } = "";

        public string ReferralBalanceID { get; set; } = "";

        public string Currency { get; set; } = "USD";
        public decimal Amount { get; set; } = 0m;

        public string Status { get; set; } = ReferralRedemptionStatus.Requested;
        
        public string RedemptionType { get; set; } = ReferralRedemptionType.Manual;

        public bool RequiresAdminReview { get; set; } = false;

        public string ProcessorPayoutID { get; set; } = "";
        public string FailureReason { get; set; } = "";

        public string Runway { get; set; } = "";

        public string Notes { get; set; } = "";

        public DateTime RequestedDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? ApprovedDate { get; set; }
        
        public DateTime? ProcessingDate { get; set; }
        
        public DateTime? PaidDate { get; set; }
        
        public DateTime? FailedDate { get; set; }
        
        public DateTime? CanceledDate { get; set; }
 
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
        
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }

}