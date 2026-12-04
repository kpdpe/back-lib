using System;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.SponsorshipPackage.Model;

// Separate purpose and key from logo access. Tokens are delivered only to the saved email.
public static class TicketAccess
{
    public sealed class Grant
    {
        public string Order { get; set; } = "";
        public string Email { get; set; } = "";
        public string EventType { get; set; } = "event";
        public string App { get; set; } = "";
        public string Runway { get; set; } = "";
        public long Expires { get; set; }
        public string Purpose { get; set; } = "public-tickets";
    }

    public static string CreateLink(string order, string email, string eventType, string app, string runway, DateTime now)
    {
        string origin = Environment.GetEnvironmentVariable("TICKETS_PUBLIC_ORIGIN");
        if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri) || uri.Scheme != "https" ||
            uri.AbsolutePath != "/" || uri.Query.Length > 0 || uri.Fragment.Length > 0)
            throw new InvalidOperationException("TICKETS_PUBLIC_ORIGIN must be an HTTPS origin.");
        var grant = new Grant { Order = order ?? "", Email = email.Trim().ToLowerInvariant(),
            EventType = eventType, App = app, Runway = runway,
            Expires = new DateTimeOffset(now.ToUniversalTime().AddDays(30)).ToUnixTimeSeconds() };
        string query = string.IsNullOrEmpty(order) ? "email=" + Uri.EscapeDataString(grant.Email) :
            "orderid=" + Uri.EscapeDataString(order) + "&eventtype=" + Uri.EscapeDataString(eventType);
        return origin.TrimEnd('/') + "/tickets?" + query + "#" + Issue(grant, Key());
    }

    public static string Issue(Grant grant, string key)
    {
        string payload = Encode(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(grant)));
        return payload + "." + Encode(Sign(payload, key));
    }

    public static Grant Verify(string token, string key, string app, string runway, DateTime now)
    {
        try
        {
            if (string.IsNullOrEmpty(token) || token.Length > 4096) throw new FormatException();
            string[] parts = token.Split('.');
            if (parts.Length != 2 || !CryptographicOperations.FixedTimeEquals(Sign(parts[0], key), Decode(parts[1])))
                throw new FormatException();
            var grant = JsonConvert.DeserializeObject<Grant>(Encoding.UTF8.GetString(Decode(parts[0])));
            if (grant == null || grant.Purpose != "public-tickets" || grant.App != app || grant.Runway != runway ||
                string.IsNullOrWhiteSpace(grant.Email) ||
                (grant.EventType != "event" && grant.EventType != "raffle" && grant.EventType != "auction") ||
                grant.Expires <= new DateTimeOffset(now.ToUniversalTime()).ToUnixTimeSeconds()) throw new FormatException();
            return grant;
        }
        catch { throw ResponseStatusFactory.Forbidden(); }
    }

    public static string Key() => Environment.GetEnvironmentVariable("TICKETS_SIGNING_KEY");
    private static byte[] Sign(string payload, string key)
    {
        if (string.IsNullOrEmpty(key) || Encoding.UTF8.GetByteCount(key) < 32)
            throw new InvalidOperationException("TICKETS_SIGNING_KEY requires at least 32 bytes.");
        return HMACSHA256.HashData(Encoding.UTF8.GetBytes(key), Encoding.UTF8.GetBytes(payload));
    }
    private static string Encode(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    private static byte[] Decode(string text)
    {
        text = text.Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(text.PadRight((text.Length + 3) / 4 * 4, '='));
    }
}
