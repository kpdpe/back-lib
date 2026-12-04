using System;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.SponsorshipPackage.Model;

// Issued only at checkout creation or to the purchase email, never by public order lookup.
public static class SponsorLogoAccess
{
    public sealed class Grant
    {
        public string Organization { get; set; }
        public string Order { get; set; }
        public string Runway { get; set; }
        public long Expires { get; set; }
    }

    public static string CreateLink(string organization, string order, string runway, DateTime now)
    {
        var origin = Environment.GetEnvironmentVariable("SPONSOR_LOGO_PUBLIC_ORIGIN");
        var secret = Environment.GetEnvironmentVariable("SPONSOR_LOGO_SIGNING_KEY");
        if (string.IsNullOrEmpty(origin) || string.IsNullOrEmpty(secret)) return null;
        if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri) || uri.Scheme != "https")
            throw new InvalidOperationException("Sponsor logo public origin must use HTTPS.");
        var grant = new Grant { Organization = organization, Order = order, Runway = runway,
            Expires = new DateTimeOffset(now.ToUniversalTime().AddDays(90)).ToUnixTimeSeconds() };
        return origin.TrimEnd('/') + "/sponsorship/manage-logo#" + Issue(grant, secret);
    }

    public static string Issue(Grant grant, string secret)
    {
        var payload = Encode(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(grant)));
        return payload + "." + Encode(Sign(payload, secret));
    }

    public static Grant Verify(string token, string secret, string runway, DateTime now)
    {
        try
        {
            if (token == null || token.Length > 2048) throw new FormatException();
            var parts = token.Split('.');
            if (parts.Length != 2 || !CryptographicOperations.FixedTimeEquals(Sign(parts[0], secret), Decode(parts[1])))
                throw new FormatException();
            var grant = JsonConvert.DeserializeObject<Grant>(Encoding.UTF8.GetString(Decode(parts[0])));
            if (grant == null || grant.Runway != runway || !Guid.TryParse(grant.Order, out _) ||
                string.IsNullOrWhiteSpace(grant.Organization) || grant.Expires <= new DateTimeOffset(now.ToUniversalTime()).ToUnixTimeSeconds())
                throw new FormatException();
            return grant;
        }
        catch { throw ResponseStatusFactory.Forbidden(); }
    }

    private static byte[] Sign(string payload, string secret)
    {
        if (string.IsNullOrEmpty(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
            throw new InvalidOperationException("Sponsor logo signing key is not configured.");
        return HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(payload));
    }
    private static string Encode(byte[] value) => Convert.ToBase64String(value).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    private static byte[] Decode(string value)
    {
        value = value.Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(value.PadRight((value.Length + 3) / 4 * 4, '='));
    }
}
