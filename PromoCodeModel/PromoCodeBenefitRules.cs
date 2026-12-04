using System;
using ScanPay.DataModel.Model;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.PromoCode.Model
{
    public static class PromoCodeBenefitRules
    {
        public const string PlatformFee = "platform_fee";
        public static bool IsBenefit(PromoCodeAttributes attributes) =>
            attributes != null && (attributes.DiscountTarget != null || attributes.BenefitDurationDays.HasValue);

        public static void Validate(PromoCodeAttributes attributes)
        {
            if (!IsBenefit(attributes)) return;
            if (attributes.DiscountTarget != PlatformFee ||
                !attributes.BenefitDurationDays.HasValue || attributes.BenefitDurationDays <= 0 ||
                attributes.BenefitDurationDays > 36500 || attributes.PercentDiscount <= 0 ||
                attributes.PercentDiscount > 100 || attributes.FixedAmountDiscount != 0)
                throw ResponseStatusFactory.BadRequest("Platform-fee benefits require discount_target=platform_fee, a duration of 1-36500 days, percent_discount of 1-100, and no fixed discount.");
        }

        public static void RejectTransactionDiscount(PromoCodeAttributes attributes)
        {
            if (IsBenefit(attributes))
                throw ResponseStatusFactory.BadRequest("Activate this platform-fee promo for the organization; it cannot discount a purchase or subscription.");
        }

        public static PromoCodeBenefit Activate(PromoCodeDb promo, string organizationID, string runway, DateTime now)
        {
            Validate(promo.CodeAttributes);
            if (!IsBenefit(promo.CodeAttributes))
                throw ResponseStatusFactory.BadRequest("This is not a platform-fee benefit promo.");
            if (promo.Runway != runway || !string.Equals(promo.StatusState, "active", StringComparison.OrdinalIgnoreCase) ||
                (promo.StartDate.HasValue && now < promo.StartDate.Value) ||
                (promo.EndDate.HasValue && now >= promo.EndDate.Value))
                throw ResponseStatusFactory.BadRequest("Promo code is not available for activation.");
            return new PromoCodeBenefit
            {
                OrganizationID = organizationID, PromoCodeID = promo.PromoCodeID, Code = promo.Code,
                Runway = runway, PercentDiscount = promo.CodeAttributes.PercentDiscount,
                StartDateUtc = now, EndDateUtc = now.AddDays(promo.CodeAttributes.BenefitDurationDays.Value)
            };
        }

        public static decimal Discount(PromoCodeBenefit benefit, decimal platformFee, DateTime now)
        {
            if (benefit == null || !benefit.IsActive || benefit.DiscountTarget != PlatformFee ||
                now < benefit.StartDateUtc || now >= benefit.EndDateUtc || platformFee <= 0 ||
                benefit.PercentDiscount <= 0 || benefit.PercentDiscount > 100) return 0;
            return Math.Min(platformFee, Math.Round(platformFee * benefit.PercentDiscount / 100m, 2, MidpointRounding.AwayFromZero));
        }

        public static void ApplyToFee(ApplicationFee fee, PromoCodeBenefit benefit, DateTime now)
        {
            // A persisted/finalized fee snapshot is reused on retries, not discounted twice.
            if (fee.PlatformFeePromoBenefit != null) return;
            fee.OriginalPlatformFee ??= fee.PlatformFee;
            fee.PlatformFeePromoDiscountAmount ??= 0;
            decimal discount = Discount(benefit, fee.PlatformFee, now);
            if (discount <= 0) return;
            fee.PlatformFee -= discount;
            fee.FeeAmount -= discount;
            fee.DiscountedFeeAmount = discount;
            fee.PlatformFeePromoDiscountAmount = discount;
            fee.PlatformFeePromoBenefit = benefit;
        }
    }
}
