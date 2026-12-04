using ServiceStack.DataAnnotations;

namespace ScanPay.DataModel.Model
{
    [Alias(PromoCodeBenefitDb.TableName)]
    public class PromoCodeBenefitDb
    {
        public const string TableName = "PromoCodeBenefit";

        [HashKey]
        public string OrganizationKey { get; set; } = "";

        [RangeKey]
        public string PromoCodeID { get; set; } = "";

        // Keep the existing JSON snapshot storage format for activated terms.
        public string Snapshot { get; set; } = "";
    }
}
