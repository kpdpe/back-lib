using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.SponsorshipPackage.Model;

public static class MultiPackageCheckout
{
    public static List<SponsorshipCheckoutRequest> Selections(SponsorshipCheckoutRequest single, List<SponsorshipCheckoutRequest> multiple)
    {
        if (single != null && multiple?.Count > 0)
            throw ResponseStatusFactory.BadRequest("Use sponsorship_checkout or sponsorship_checkouts, not both.");
        var selections = multiple?.Count > 0 ? multiple : single == null ? new() : new List<SponsorshipCheckoutRequest> { single };
        if (selections.Count > 10 || selections.Any(value => value == null) ||
            selections.Select(value => value.PackageID).Distinct(StringComparer.Ordinal).Count() != selections.Count)
            throw ResponseStatusFactory.BadRequest("Select up to 10 distinct sponsorship packages; use quantity for repeated packages.");
        return selections;
    }

    public static async Task<TicketOrderDb> CreateAsync(string orderID, string organization, string email,
        List<SponsorshipCheckoutRequest> selections, string runway, ILambdaContext context)
    {
        if (selections.Count == 0) return null;
        var orders = new List<TicketOrderDb>();
        foreach (var selection in selections)
        {
            var package = await DbCRUD<SponsorshipPackageDb>.ReadConsistentAsync(selection.PackageID, context);
            var parent = await DbCRUD<EventDb>.ReadConsistentAsync(selection.EventID, context);
            if (package == null) throw ResponseStatusFactory.NotFound("Sponsorship package not found.");
            package.IncludedRaffleBundlesJson = await SponsorshipRaffleBenefits.ResolveAsync(
                SponsorshipRaffleBenefits.Read(package.IncludedRaffleBundlesJson), organization, selection.EventID, context);
            orders.Add(SponsorshipCheckoutOrder.Create(orderID, organization, email, selection, package, parent, DateTime.UtcNow, runway));
        }
        var result = orders[0];
        if (orders.Count > 1)
        {
            result.SponsorshipCheckout.PackagesJson = JsonConvert.SerializeObject(orders.Select(order => order.SponsorshipCheckout));
            result.TotalAmount = orders.Sum(order => order.TotalAmount);
        }
        return result;
    }

    public static List<SponsorshipCheckout> Lines(SponsorshipCheckout checkout) =>
        string.IsNullOrWhiteSpace(checkout?.PackagesJson) || checkout.PackagesJson == "[]"
            ? checkout == null ? new() : new List<SponsorshipCheckout> { checkout }
            : JsonConvert.DeserializeObject<List<SponsorshipCheckout>>(checkout.PackagesJson);

    public static decimal Amount(SponsorshipCheckout checkout) => Lines(checkout).Sum(line => checked(line.UnitPrice * line.Quantity));
    public static List<SponsorshipPurchaseDb> Purchases(SponsorshipPurchaseDb purchase) =>
        string.IsNullOrWhiteSpace(purchase.PackagesJson) || purchase.PackagesJson == "[]"
            ? new List<SponsorshipPurchaseDb> { purchase }
            : JsonConvert.DeserializeObject<List<SponsorshipPurchaseDb>>(purchase.PackagesJson);

    public static SponsorshipPurchaseSummary Summary(TicketOrderDb order, SponsorshipPurchaseDb purchase = null) =>
        SponsorshipPurchaseSummaries.Create(order, purchase);
}

public sealed class SponsorshipReservationLine
{
    public SponsorshipPurchaseDb Purchase { get; set; }
    public SponsorshipPackageDb Package { get; set; }
    public EventDb Event { get; set; }
}
