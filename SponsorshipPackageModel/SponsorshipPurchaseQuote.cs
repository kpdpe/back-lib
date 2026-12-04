using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.SponsorshipPackage.Model
{
    /// <summary>
    /// A server-calculated quote. The caller must load fresh package/event records and
    /// conditionally reserve inventory before charging; a quote does not reserve stock.
    /// </summary>
    public sealed class SponsorshipPurchaseQuote
    {
        public string SponsorshipPackageID { get; private set; }
        public string OrganizationID { get; private set; }
        public string EventID { get; private set; }
        public string CampaignID { get; private set; }
        public string PackageName { get; private set; }
        public long Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal BaseAmount { get; private set; }
        public string IncludedRaffleBundlesJson { get; private set; } = "[]";
        public long IncludedAdmissions { get; private set; }

        private SponsorshipPurchaseQuote() { }

        public static SponsorshipPurchaseQuote Create(
            SponsorshipPackageDb package,
            EventDb eventRecord,
            string organizationID,
            string eventID,
            string sponsorshipPackageID,
            long quantity,
            DateTime utcNow)
        {
            if (string.IsNullOrWhiteSpace(organizationID) ||
                string.IsNullOrWhiteSpace(eventID) ||
                string.IsNullOrWhiteSpace(sponsorshipPackageID))
                throw ResponseStatusFactory.BadRequest("Organization, event, and sponsorship package IDs are required.");

            if (quantity <= 0)
                throw ResponseStatusFactory.BadRequest("Sponsorship quantity must be greater than zero.");

            if (package == null ||
                !string.Equals(package.SponsorshipPackageID, sponsorshipPackageID, StringComparison.Ordinal) ||
                !string.Equals(package.AccountID, organizationID, StringComparison.Ordinal) ||
                !string.Equals(package.EventID, eventID, StringComparison.Ordinal))
                throw ResponseStatusFactory.NotFound("Sponsorship package not found for this organization and event.");

            if (eventRecord == null ||
                !string.Equals(eventRecord.EventID, eventID, StringComparison.Ordinal) ||
                !string.Equals(eventRecord.AccountID, organizationID, StringComparison.Ordinal))
                throw ResponseStatusFactory.NotFound("Event not found for this organization.");

            var eventState = StatusStateType.StringToStatus(eventRecord.StatusState);
            if (eventState != StatusStateType.Type.Created &&
                eventState != StatusStateType.Type.Open &&
                eventState != StatusStateType.Type.Running)
                throw ResponseStatusFactory.Conflict("Event is not open for sponsorship purchases.");

            // An explicit end date is authoritative. Do not assume that an event
            // without an end date stops selling sponsorships at its start time.
            // Legacy event creation stores DateTime.MinValue when no end date is supplied.
            if (eventRecord.EventEndDateTime.HasValue && eventRecord.EventEndDateTime.Value != DateTime.MinValue &&
                eventRecord.EventEndDateTime.Value <= utcNow)
                throw ResponseStatusFactory.Conflict("Event has ended.");

            if (!package.Available)
                throw ResponseStatusFactory.Conflict("Sponsorship package is unavailable.");

            // The current package schema has finite quantities and no unlimited flag.
            if (package.QuantityAvailable <= 0 || package.QuantityRemaining < quantity ||
                package.QuantityRemaining > package.QuantityAvailable)
                throw ResponseStatusFactory.Conflict("Sponsorship package has insufficient or invalid availability.");

            if (package.Price < 0 || decimal.Round(package.Price, 2) != package.Price ||
                package.IncludedAdmissions < 0)
                throw ResponseStatusFactory.Conflict("Sponsorship package has invalid pricing or admission configuration.");

            var raffleBenefits = SponsorshipRaffleBenefits.Read(package.IncludedRaffleBundlesJson);
            if (raffleBenefits.Count > 0 && eventRecord.EventType == "raffle" &&
                (!eventRecord.Display || !eventRecord.DrawingDateTime.HasValue || eventRecord.DrawingDateTime.Value <= utcNow))
                throw ResponseStatusFactory.Conflict("This raffle is not open for included-entry purchases or its drawing deadline has passed.");

            try
            {
                return new SponsorshipPurchaseQuote
                {
                    SponsorshipPackageID = package.SponsorshipPackageID,
                    OrganizationID = package.AccountID,
                    EventID = package.EventID,
                    CampaignID = eventRecord.CampaignID,
                    PackageName = package.Name,
                    Quantity = quantity,
                    UnitPrice = package.Price,
                    BaseAmount = checked(package.Price * quantity),
                    IncludedRaffleBundlesJson = Newtonsoft.Json.JsonConvert.SerializeObject(SponsorshipRaffleBenefits.Scale(SponsorshipRaffleBenefits.Read(package.IncludedRaffleBundlesJson), quantity)),
                    IncludedAdmissions = checked(package.IncludedAdmissions * quantity)
                };
            }
            catch (OverflowException)
            {
                throw ResponseStatusFactory.BadRequest("Sponsorship quantity exceeds the supported purchase amount or admission count.");
            }
        }
    }
}
