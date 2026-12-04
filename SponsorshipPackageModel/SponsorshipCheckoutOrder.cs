using System;
using System.Net.Mail;
using ScanPay.DataModel.Model;
using static ScanPay.Utility.Model.ResponseStatusException;
namespace ScanPay.SponsorshipPackage.Model
{
    public static class SponsorshipCheckoutOrder
    {
        public static TicketOrderDb Create(string id, string organizationID, string email,
            SponsorshipCheckoutRequest request, SponsorshipPackageDb package, EventDb parent, DateTime now, string runway)
        {
            if (request == null || !Guid.TryParse(id, out _)) throw ResponseStatusFactory.BadRequest("A valid checkout is required.");
            var quote = SponsorshipPurchaseQuote.Create(package, parent, organizationID, request.EventID, request.PackageID, request.Quantity, now);
            if (!MailAddress.TryCreate(email, out var address) || address.Address != email.Trim() || string.IsNullOrWhiteSpace(request.PayerName))
                throw ResponseStatusFactory.BadRequest("Contact name and a valid email are required.");
            var sponsor = request.Sponsor ?? new EventSponsor();
            if (package.CollectOrganizationName && string.IsNullOrWhiteSpace(sponsor.SponsorName))
                throw ResponseStatusFactory.BadRequest("Sponsor organization name is required.");
            // Logo collection is deferred; missing branding must not block a sponsorship purchase.
            foreach (var url in new[] { sponsor.LogoUrl, sponsor.WebsiteUrl })
                if (!string.IsNullOrWhiteSpace(url) && (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != "https"))
                    throw ResponseStatusFactory.BadRequest("Sponsor links must use HTTPS.");
            if (package.RequireAdditionalInfo && string.IsNullOrWhiteSpace(request.AdditionalInfo))
                throw ResponseStatusFactory.BadRequest("Additional sponsor information is required.");
            if (request.PayerName.Length > 200 || email.Length > 254 || (sponsor.SponsorName?.Length ?? 0) > 200 ||
                (sponsor.Phone?.Length ?? 0) > 50 || (sponsor.LogoUrl?.Length ?? 0) > 2048 ||
                (sponsor.WebsiteUrl?.Length ?? 0) > 2048 || (request.AdditionalInfo?.Length ?? 0) > 4000)
                throw ResponseStatusFactory.BadRequest("Sponsor details exceed the supported length.");
            return new TicketOrderDb {
                TicketOrderID = id, PayeeAccountID = organizationID, Email = email.Trim().ToLowerInvariant(),
                TotalAmount = quote.BaseAmount, CreateDate = now, LastUpdate = now, Runway = runway,
                SponsorshipCheckout = new SponsorshipCheckout {
                    PackageID = quote.SponsorshipPackageID, EventID = quote.EventID, PackageName = quote.PackageName,
                    PayerName = request.PayerName.Trim(), Quantity = quote.Quantity, UnitPrice = quote.UnitPrice,
                    IncludedAdmissions = quote.IncludedAdmissions, IncludedRaffleBundlesJson = quote.IncludedRaffleBundlesJson, AdditionalInfo = request.AdditionalInfo?.Trim() ?? "",
                    Sponsor = new EventSponsor { SponsorName = sponsor.SponsorName?.Trim() ?? "", Phone = sponsor.Phone?.Trim() ?? "",
                        LogoUrl = sponsor.LogoUrl?.Trim() ?? "", WebsiteUrl = sponsor.WebsiteUrl?.Trim() ?? "" }
                }
            };
        }

        public static TicketOrder ToOrder(TicketOrderDb order, SponsorshipPurchaseDb purchase = null)
        {
            var checkout = order.SponsorshipCheckout;
            return new TicketOrder {
                //TicketOrderID = order.TicketOrderID, OrderNumber = order.OrderNumber, PayeeAccountID = order.PayeeAccountID,
                TicketOrderID = order.TicketOrderID, OrderNumber = string.IsNullOrWhiteSpace(order.OrderNumber) ? order.TicketOrderNumber : order.OrderNumber, PayeeAccountID = order.PayeeAccountID,
                Email = order.Email, TotalAmount = order.TotalAmount, Date = order.CreateDate,
                PayerAccountID = order.PayerAccountID, DiscountAmount = order.DiscountAmount,
                AppliedPromoCodes = order.AppliedPromoCodes, AdditionalInfo = order.AdditionalInfo, Notes = order.Notes,
                StatusState = purchase?.PaymentState ?? order.StatusState, TransactionID = purchase?.TransactionID ?? "",
                SponsorshipPurchase = MultiPackageCheckout.Summary(order, purchase)
            };
        }
        public static void ValidateQuote(TicketOrderDb order, SponsorshipPurchaseQuote quote)
        {
            var checkout = order.SponsorshipCheckout;
            if (checkout == null || order.PayeeAccountID != quote.OrganizationID || checkout.PackageID != quote.SponsorshipPackageID ||
                checkout.EventID != quote.EventID || checkout.Quantity != quote.Quantity || checkout.UnitPrice != quote.UnitPrice ||
                checkout.IncludedRaffleBundlesJson != quote.IncludedRaffleBundlesJson || checkout.IncludedAdmissions != quote.IncludedAdmissions || checkout.CartAmount < 0 || order.TotalAmount != checked(quote.BaseAmount + checkout.CartAmount))
                throw ResponseStatusFactory.Conflict("Sponsorship pricing or benefits changed. Return to checkout and review the package.");
        }
    }
}
