using System;
using Amazon;
using Amazon.Lambda.Core;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using ScanPay.Utility.Model.AWS;
using System.Collections.Concurrent;
namespace ScanPay.DataModel.Model;

/// <summary>Resolve settings by invoked environment so publishing one package to both aliases is safe.</summary>
public sealed record EmailUnsubscribeConfiguration(string Url, string SigningKey)
{
    private static readonly ConcurrentDictionary<string, (DateTime Until, string Key)> Secrets = new();
    private static readonly object Gate = new();
    public static EmailUnsubscribeConfiguration Load(ILambdaContext context)
    {
        string environment = AWSBaseClass.GetAlias(context);
        return Resolve(environment, name => EmailOperationalConfiguration.Get(context, name), secretId => {
            lock (Gate)
            {
                if (Secrets.TryGetValue(secretId, out var cached) && cached.Until > DateTime.UtcNow) return cached.Key;
                using var client = new AmazonSecretsManagerClient(RegionEndpoint.USEast1);
                string key = client.GetSecretValueAsync(new GetSecretValueRequest { SecretId = secretId }).GetAwaiter().GetResult().SecretString;
                ValidateKey(key);
                Secrets[secretId] = (DateTime.UtcNow.AddMinutes(5), key);
                return key;
            }
        });
    }

    public static EmailUnsubscribeConfiguration Resolve(string environment, Func<string,string?> read, Func<string,string> readSecret)
    {
        if (environment != "dev" && environment != "prod") throw new InvalidOperationException("Unsupported email environment.");
        string reference = read("EMAIL_UNSUBSCRIBE_SECRET_ID") ?? "";
        // Alias isolation also applies to secret lookup; never accept a production reference on stage.
        if (reference != "giveanywhere/" + environment + "/email-unsubscribe")
            throw new InvalidOperationException("Unsubscribe secret reference is not configured for this environment.");
        string key = readSecret(reference);
        return Load(environment, name => name == "EMAIL_UNSUBSCRIBE_SIGNING_KEY" ? key : read(name));
    }

    // Explicit dependency injection for validation/tests; no process-environment fallback.
    public static EmailUnsubscribeConfiguration Load(string environment, Func<string, string?> read)
    {
        string suffix = EmailSendEligibilityService.EnvironmentName(environment).ToUpperInvariant();
        string? Read(string name) => read(name + "_" + suffix) ?? read(name);
        string url = Read("EMAIL_UNSUBSCRIBE_URL") ?? "";
        if (!Uri.TryCreate(url, UriKind.Absolute, out var endpoint) || endpoint.Scheme != "https" ||
            endpoint.Query.Length != 0 || endpoint.Fragment.Length != 0 || endpoint.UserInfo.Length != 0)
            throw new InvalidOperationException("HTTPS unsubscribe endpoint is not configured.");
        string key = Read("EMAIL_UNSUBSCRIBE_SIGNING_KEY") ?? "";
        ValidateKey(key);
        return new(url, key);
    }
    private static void ValidateKey(string key)
    {
        try { if (string.IsNullOrWhiteSpace(key) || Convert.FromBase64String(key).Length < 32) throw new FormatException(); }
        catch (FormatException) { throw new InvalidOperationException("Unsubscribe signing key requires at least 256 bits."); }
    }
}
