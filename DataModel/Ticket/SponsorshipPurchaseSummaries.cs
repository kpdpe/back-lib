using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace ScanPay.DataModel.Model;

public static class SponsorshipPurchaseSummaries
{
    private static List<SponsorshipCheckout> CheckoutLines(SponsorshipCheckout checkout) =>
        string.IsNullOrWhiteSpace(checkout.PackagesJson) || checkout.PackagesJson == "[]"
            ? new() { checkout } : JsonConvert.DeserializeObject<List<SponsorshipCheckout>>(checkout.PackagesJson);
    private static List<SponsorshipPurchaseDb> PurchaseLines(SponsorshipPurchaseDb purchase) =>
        string.IsNullOrWhiteSpace(purchase.PackagesJson) || purchase.PackagesJson == "[]"
            ? new() { purchase } : JsonConvert.DeserializeObject<List<SponsorshipPurchaseDb>>(purchase.PackagesJson);
    public static SponsorshipPurchaseSummary FromRaffle(RaffleTicketOrderDb order, SponsorshipPurchaseDb purchase) =>
        Create(new TicketOrderDb { TicketOrderID = order.TicketOrderID, PayeeAccountID = order.PayeeAccountID,
            SponsorshipCheckout = order.SponsorshipCheckout }, purchase);
    public static SponsorshipPurchaseSummary Create(TicketOrderDb order, SponsorshipPurchaseDb purchase = null)
    {
        if (order?.SponsorshipCheckout == null && purchase == null) return null;
        var lines = purchase == null ? CheckoutLines(order.SponsorshipCheckout).Select(line => new SponsorshipPurchaseSummary {
            OrderID = order.TicketOrderID, OrganizationID = order.PayeeAccountID, EventID = line.EventID,
            SponsorshipPackageID = line.PackageID, PackageName = line.PackageName, Quantity = line.Quantity,
            UnitPrice = line.UnitPrice, BaseAmount = checked(line.Quantity * line.UnitPrice),
            IncludedAdmissions = line.IncludedAdmissions, PaymentState = "unpaid", FulfillmentState = "pending"
        }).ToList() : PurchaseLines(purchase).Select(line => new SponsorshipPurchaseSummary {
            OrderID = line.OrderID, OrganizationID = line.OrganizationID, EventID = line.EventID,
            SponsorshipPackageID = line.SponsorshipPackageID, PackageName = line.PackageName,
            Quantity = line.Quantity, UnitPrice = line.UnitPrice, BaseAmount = line.BaseAmount,
            IncludedAdmissions = line.IncludedAdmissions, PaymentState = purchase.PaymentState,
            FulfillmentState = purchase.FulfillmentState
        }).ToList();
        if (lines.Count == 1) return lines[0];
        return new SponsorshipPurchaseSummary { OrderID = purchase?.OrderID ?? order.TicketOrderID,
            OrganizationID = lines[0].OrganizationID, EventID = lines[0].EventID,
            PackageName = string.Join(", ", lines.Select(line => line.PackageName)), Quantity = lines.Sum(line => line.Quantity),
            BaseAmount = lines.Sum(line => line.BaseAmount), IncludedAdmissions = lines.Sum(line => line.IncludedAdmissions),
            PaymentState = lines[0].PaymentState, FulfillmentState = lines[0].FulfillmentState, Packages = lines };
    }
}
