using System;

namespace ScanPay.DataModel.Model
{
    // Persisted snapshot in PromoCodeBenefit. Code edits do not rewrite granted terms.
    public class PromoCodeBenefit
    {
        public string OrganizationID { get; set; } = "";
        public string PromoCodeID { get; set; } = "";
        public string Code { get; set; } = "";
        public string Runway { get; set; } = "";
        public string DiscountTarget { get; set; } = "platform_fee";
        public int PercentDiscount { get; set; }
        public DateTime StartDateUtc { get; set; }
        public DateTime EndDateUtc { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
