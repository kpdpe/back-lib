using System;
namespace ScanPay.DataModel.Model;

/// <summary>Resolve settings by invoked environment so publishing one package to both aliases is safe.</summary>
public sealed record EmailUnsubscribeConfiguration(string Url, string SigningKey)
{
    public static EmailUnsubscribeConfiguration Load(string environment, Func<string, string?>? read = null)
    {
        read ??= Environment.GetEnvironmentVariable;
        string suffix = EmailSendEligibilityService.EnvironmentName(environment).ToUpperInvariant();
        string? Read(string name) => read(name + "_" + suffix) ?? read(name);
        string url = Read("EMAIL_UNSUBSCRIBE_URL") ?? "";
        if (!Uri.TryCreate(url, UriKind.Absolute, out var endpoint) || endpoint.Scheme != "https" ||
            endpoint.Query.Length != 0 || endpoint.Fragment.Length != 0 || endpoint.UserInfo.Length != 0)
            throw new InvalidOperationException("HTTPS unsubscribe endpoint is not configured.");
        string key = Read("EMAIL_UNSUBSCRIBE_SIGNING_KEY") ?? "";
        try { if (Convert.FromBase64String(key).Length < 32) throw new FormatException(); }
        catch (FormatException) { throw new InvalidOperationException("Unsubscribe signing key requires at least 256 bits."); }
        return new(url, key);
    }
}
