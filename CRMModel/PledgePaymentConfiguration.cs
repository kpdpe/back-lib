using System;
using System.Collections.Concurrent;
using System.Text;
using System.Threading.Tasks;
using Amazon;
using Amazon.Lambda.Core;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using ScanPay.Utility.Model.AWS;

namespace ScanPay.CRM.Model;

public static class PledgePaymentConfiguration
{
    public sealed class Settings
    {
        public string SigningKey { get; init; }
        public string PublicOrigin { get; init; }
    }
    private static readonly ConcurrentDictionary<string, (Settings Value, DateTimeOffset Until)> Cache = new();

    // Select only from trusted Lambda alias metadata, never request fields or a deploy-time environment label.
    public static async Task<Settings> GetAsync(ILambdaContext context)
    {
        if (context == null)
            return new Settings { SigningKey = PledgePaymentAccess.Key(), PublicOrigin = Environment.GetEnvironmentVariable("PLEDGE_LINK_PUBLIC_ORIGIN") };
        string app = AWSBaseClass.GetAliasApp(context), runway = AWSBaseClass.GetAlias(context);
        string cacheKey = app + ":" + runway;
        if (Cache.TryGetValue(cacheKey, out var entry) && entry.Until > DateTimeOffset.UtcNow) return entry.Value;
        var settings = await ResolveAsync(app, runway, async secretId => {
            using var client = new AmazonSecretsManagerClient(RegionEndpoint.USEast1);
            var response = await client.GetSecretValueAsync(new GetSecretValueRequest { SecretId = secretId });
            return response.SecretString;
        });
        Cache[cacheKey] = (settings, DateTimeOffset.UtcNow.AddMinutes(5));
        return settings;
    }

    public static Settings LegacyLinkSettings(ILambdaContext context)
    {
        string app = AWSBaseClass.GetAliasApp(context), runway = AWSBaseClass.GetAlias(context);
        if (app != "gany" || (runway != "dev" && runway != "prod"))
            throw new InvalidOperationException("Pledge links require a supported environment alias.");
        return new Settings { PublicOrigin = runway == "prod"
            ? "https://givenow.gogiveanywhere.com" : "https://stage.givenow.gogiveanywhere.com" };
    }
    public static async Task<Settings> ResolveAsync(string app, string runway, Func<string, Task<string>> readSecret)
    {
        if (app != "gany" || (runway != "dev" && runway != "prod"))
            throw new InvalidOperationException("Pledge links require a supported environment alias.");
        string key = await readSecret("giveanywhere/" + runway + "/pledge-payment-link");
        if (string.IsNullOrEmpty(key) || Encoding.UTF8.GetByteCount(key) < 32)
            throw new InvalidOperationException("Pledge signing configuration is unavailable.");
        return new Settings { SigningKey = key, PublicOrigin = runway == "prod"
            ? "https://givenow.gogiveanywhere.com" : "https://stage.givenow.gogiveanywhere.com" };
    }
}
