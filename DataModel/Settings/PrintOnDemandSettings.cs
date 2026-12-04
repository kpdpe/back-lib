using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PrintOnDemandCatalogSettings
    {
        public string Name { get; set; } = "";
        public string ProductID { get; set; } = "";
        public List<string> VariantIDs { get; set; } = new();
        public string Placement { get; set; } = "";
        public int MinimumWidth { get; set; }
        public int MinimumHeight { get; set; }
    }

    public class PrintOnDemandProviderSettings
    {
        public string CatalogMode { get; set; } = "curated";
        public Dictionary<string, PrintOnDemandCatalogSettings> Catalog { get; set; } = new();
        public string StoreID { get; set; } = "";
        public string Token { get; set; } = "";
        public Dictionary<string, string> Options { get; set; } = new();
        public List<string> SupportedCountries { get; set; } = new();
        public int Priority { get; set; } = 100;
        public Dictionary<string, int> CountryPriorities { get; set; } = new();
    }

    public sealed class PrintOnDemandPublishingResources
    {
        public string ConfigurationRunway { get; set; } = "";
        public string Runway { get; set; } = "";
        public string ArtworkBucket { get; set; } = "";
        public string PublicationsTable { get; set; } = "";

        public void Validate(string expectedScope, string expectedRunway)
        {
            if (ConfigurationRunway != expectedScope || Runway != expectedRunway ||
                string.IsNullOrWhiteSpace(ArtworkBucket) || string.IsNullOrWhiteSpace(PublicationsTable))
                throw new InvalidOperationException("POD publishing resources are missing or belong to another runway.");
        }
    }

    public class PrintOnDemandSettings
    {
        [JsonProperty("publishing_resources")]
        public PrintOnDemandPublishingResources PublishingResources { get; set; } = new();
        [JsonProperty("publishing_enabled")]
        public bool PublishingEnabled { get; set; }

        [JsonProperty("enabled")]
        public bool Enabled { get; set; }

        // Platform-owned credentials: nonprofits do not need provider accounts.
        [JsonProperty("providers")]
        public Dictionary<string, PrintOnDemandProviderSettings> Providers { get; set; } = new();

        // Legacy installations can continue using explicit organization connections.
        [JsonProperty("accounts")]
        public Dictionary<string, Dictionary<string, PrintOnDemandProviderSettings>> Accounts { get; set; } = new();

        public async Task<Dictionary<string, PrintOnDemandProviderSettings>> ResolveAccountAsync(
            string accountID, Func<string, Task<string>> decrypt, bool forPublishing = false)
        {
            if (!(forPublishing ? PublishingEnabled : Enabled)) throw new InvalidOperationException("Print-on-demand fulfillment is disabled.");
            if (string.IsNullOrWhiteSpace(accountID))
                throw new InvalidOperationException("An organization is required.");
            Dictionary<string, PrintOnDemandProviderSettings>? configured = null;
            if (Accounts != null) Accounts.TryGetValue(accountID, out configured);
            configured ??= Providers;
            if (configured == null || configured.Count == 0)
                throw new InvalidOperationException("Print-on-demand provider is not configured for this organization.");

            // Never put plaintext back into the shared AppConfig cache.
            var providers = JsonConvert.DeserializeObject<Dictionary<string, PrintOnDemandProviderSettings>>(
                JsonConvert.SerializeObject(configured)) ?? new();
            foreach (var provider in providers.Values)
            {
                if (provider == null || string.IsNullOrWhiteSpace(provider.Token)) continue;
                try { provider.Token = await decrypt(provider.Token); }
                catch { throw new InvalidOperationException("Unable to decrypt print-on-demand credentials."); }
            }
            return providers;
        }
    }
}
