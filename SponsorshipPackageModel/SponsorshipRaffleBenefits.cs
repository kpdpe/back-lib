using Amazon.Lambda.Core;
using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
namespace ScanPay.SponsorshipPackage.Model
{
    public static class SponsorshipRaffleBenefits
    {
        public static List<SponsorshipRaffleBundle> Read(string json) =>
            string.IsNullOrWhiteSpace(json) ? new() : JsonConvert.DeserializeObject<List<SponsorshipRaffleBundle>>(json) ?? new();

        public static List<SponsorshipRaffleBundle> Resolve(IEnumerable<SponsorshipRaffleBundle> selections,
            EventDb parent, IEnumerable<RafflePrizeDb> prizes, string organization, string eventID)
        {
            if (parent == null || parent.AccountID != organization || parent.EventID != eventID)
                throw ResponseStatusFactory.NotFound("Event not found for this organization.");
            bool eventLevel = parent.EventType == "raffle" && parent.DrawingLevel == "event";
            var available = prizes.Where(p => p.AccountID == organization && p.EventID == eventID &&
                p.AvailableQuantity > 0 && string.Equals(p.StatusState, "open", StringComparison.OrdinalIgnoreCase)).ToList();
            var result = new List<SponsorshipRaffleBundle>();
            var keys = new HashSet<string>();
            foreach (var selection in selections ?? Array.Empty<SponsorshipRaffleBundle>())
            {
                var prize = available.Find(p => p.RafflePrizeID == selection?.PrizeID);
                var bundle = parent.RaffleBundles?.Find(b => b.BundleID == selection?.BundleID && b.Available);
                if (selection == null || (eventLevel ? !string.IsNullOrWhiteSpace(selection.PrizeID) : prize == null) || bundle == null || bundle.EntriesPerBundle < 1 || selection.BundleQuantity < 1 ||
                    !keys.Add(selection.PrizeID + ":" + selection.BundleID))
                    throw ResponseStatusFactory.BadRequest("Select an available bundle and a positive quantity without duplicates. Prize-level raffles require an available prize; event-level raffles must not specify a prize.");
                result.Add(new SponsorshipRaffleBundle { PrizeID = eventLevel ? "" : prize.RafflePrizeID, PrizeName = eventLevel ? "Entire raffle" : prize.Name,
                    BundleID = bundle.BundleID, BundleName = bundle.Name, EntriesPerBundle = bundle.EntriesPerBundle,
                    BundleQuantity = selection.BundleQuantity });
            }
            // Raffle benefits are optional. Validate every selected allocation,
            // but do not require a sponsorship to include raffle entries.
            Scale(result, 1);
            return result;
        }

        public static List<SponsorshipRaffleBundle> Scale(IEnumerable<SponsorshipRaffleBundle> source, long quantity)
        {
            try {
                if (quantity < 1) throw new OverflowException();
                var result = source.Select(line => new SponsorshipRaffleBundle {
                    PrizeID = line.PrizeID, PrizeName = line.PrizeName, BundleID = line.BundleID, BundleName = line.BundleName,
                    EntriesPerBundle = line.EntriesPerBundle, BundleQuantity = checked(line.BundleQuantity * quantity)
                }).ToList();
                if (result.Any(line => line.BundleQuantity < 1 || line.EntriesPerBundle < 1) || result.Sum(line => line.IncludedEntries) > 10000)
                    throw new OverflowException();
                return result;
            } catch (OverflowException) { throw ResponseStatusFactory.BadRequest("Included raffle entries must be positive and cannot exceed 10,000 per purchase."); }
        }

        public static async Task<string> ResolveAsync(IEnumerable<SponsorshipRaffleBundle> selections, string organization, string eventID, ILambdaContext context)
        {
            var parent = await DbCRUD<EventDb>.ReadAsync(eventID, context);
            var prizes = new List<RafflePrizeDb>();
            var query = new QueryRequest { TableName = "RafflePrize", IndexName = "EventID-index",
                KeyConditionExpression = "EventID = :event", ExpressionAttributeValues = new() { [":event"] = new AttributeValue(eventID) } };
            await foreach (var indexed in DbCRUD<RafflePrizeDb>.QueryAsync(query, context)) {
                var current = await DbCRUD<RafflePrizeDb>.ReadAsync(indexed.RafflePrizeID, context);
                if (current != null) prizes.Add(current);
            }
            return JsonConvert.SerializeObject(Resolve(selections, parent, prizes, organization, eventID));
        }
    }
}
