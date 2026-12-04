using System;
using System.Collections.Generic;
using System.Linq;
using ScanPay.DataModel.Model;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.SponsorshipPackage.Model
{
    public static class SponsorshipCart
    {
        public static List<AppliedPromoCode> NormalizePromotions(List<AppliedPromoCode> promotions) =>
            (promotions ?? new()).Where(p => p != null &&
                (!string.IsNullOrWhiteSpace(p.PromoCode) || !string.IsNullOrWhiteSpace(p.PromoCodeID) ||
                 p.DiscountAmount != 0 || p.DiscountCategoryItems?.Count > 0)).ToList();

        public static void Attach(TicketOrderDb order, string channel, decimal amount)
        {
            if (order?.SponsorshipCheckout == null || amount < 0 || decimal.Round(amount, 2) != amount ||
                (channel != "" && channel != "event" && channel != "raffle") || (channel == "" && amount != 0))
                throw ResponseStatusFactory.BadRequest("Invalid sponsorship cart.");
            order.SponsorshipCheckout.CartChannel = channel;
            order.SponsorshipCheckout.CartAmount = amount;
            order.TotalAmount = checked(MultiPackageCheckout.Amount(order.SponsorshipCheckout) + amount);
        }

        public static TicketOrderDb FromRaffle(RaffleTicketOrderDb order) => order == null ? null : new TicketOrderDb {
            TicketOrderID = order.TicketOrderID, PayeeAccountID = order.PayeeAccountID,
            PayerAccountID = order.PayerAccountID, Email = order.ContactInfo?.Email ?? "",
            OrderNumber = order.OrderNumber, TotalAmount = order.TotalAmount, Runway = order.Runway,
            SponsorshipCheckout = order.SponsorshipCheckout, CreateDate = order.CreateDate,
            DiscountAmount = order.DiscountAmount, AppliedPromoCodes = order.AppliedPromoCodes
        };

        public static decimal PaymentAmount(SponsorshipPurchaseDb purchase) => checked(purchase.BaseAmount + purchase.CartAmount);
    }
}
