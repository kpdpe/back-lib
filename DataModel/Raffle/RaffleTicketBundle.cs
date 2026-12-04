using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
namespace ScanPay.DataModel.Model
{
    public sealed class RaffleTicketBundle
    {
        [JsonProperty("bundle_id")] public string BundleID { get; set; } = "";
        [JsonProperty("name")] public string Name { get; set; } = "";
        [JsonProperty("entries_per_bundle"), JsonConverter(typeof(WholeRaffleQuantityConverter))] public int EntriesPerBundle { get; set; } = 1;
        [JsonProperty("price")] public decimal Price { get; set; }
        [JsonProperty("available")] public bool Available { get; set; } = true;

        public static void Validate(IEnumerable<RaffleTicketBundle> bundles)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var bundle in bundles)
            {
                if (bundle == null || string.IsNullOrWhiteSpace(bundle.BundleID) || !ids.Add(bundle.BundleID) ||
                    string.IsNullOrWhiteSpace(bundle.Name) || !names.Add(bundle.Name.Trim()) ||
                    bundle.EntriesPerBundle < 1 || bundle.EntriesPerBundle > 10000 || bundle.Price <= 0 || decimal.Round(bundle.Price, 2) != bundle.Price)
                    throw new InvalidOperationException("Raffle bundles require unique IDs and names, positive entries and price.");
            }
        }
        public static string EntryID(string orderID, int lineIndex, long entryIndex)
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes($"{orderID}:raffle:{lineIndex}:{entryIndex}");
            var hash = System.Security.Cryptography.SHA256.HashData(bytes);
            return new Guid(hash.Take(16).ToArray()).ToString();
        }

        public RaffleEventTicket CreateOrderLine(string eventID, string prizeID, long bundleQuantity)
        {
            Validate(new[] { this });
            if (!Available || bundleQuantity < 1) throw new InvalidOperationException("Select an available bundle and a positive quantity.");
            long entries = checked(bundleQuantity * EntriesPerBundle);
            if (entries > 10000) throw new InvalidOperationException("A raffle purchase cannot exceed 10,000 entries.");
            decimal total = checked(bundleQuantity * Price);
            return new RaffleEventTicket {
                EventID = eventID, PrizeID = prizeID, BundleID = BundleID, BundleName = Name,
                BundleQuantity = bundleQuantity, EntriesPerBundle = EntriesPerBundle, BundlePrice = Price,
                Quantity = entries, Price = Price / EntriesPerBundle, LineTotal = total
            };
        }
    }
}
