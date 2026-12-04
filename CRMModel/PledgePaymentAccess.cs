using System;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;

namespace ScanPay.CRM.Model;

// A bearer capability for one pledge lookup, never for CRM or wallet access.
public static class PledgePaymentAccess
{
    public sealed class Grant
    {
        public string Purpose { get; set; } = "pledge-payment-lookup-v1";
        public string Organization { get; set; }
        public string Contact { get; set; }
        public string Pledge { get; set; }
        public string App { get; set; }
        public string Runway { get; set; }
        public long Issued { get; set; }
        public long Expires { get; set; }
    }

    public static string Key() => Environment.GetEnvironmentVariable("PLEDGE_LINK_SIGNING_KEY");

    public static string Issue(DonorPledgeDb pledge, string app, string runway, DateTimeOffset now, string signingKey = null)
    {
        if (pledge == null || !RecipientEligibility.MatchesRunway(pledge.Runway, runway) || pledge.BalanceAmount <= 0 ||
            string.IsNullOrWhiteSpace(pledge.OrganizationID) || string.IsNullOrWhiteSpace(pledge.DonorContactID) ||
            string.IsNullOrWhiteSpace(pledge.DonorPledgeID) || string.IsNullOrWhiteSpace(app) || string.IsNullOrWhiteSpace(runway))
            throw new UnauthorizedAccessException();
        var grant = new Grant { Organization = pledge.OrganizationID, Contact = pledge.DonorContactID,
            Pledge = pledge.DonorPledgeID, App = app, Runway = runway,
            Issued = now.ToUnixTimeSeconds(), Expires = now.AddDays(7).ToUnixTimeSeconds() };
        string payload = Encode(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(grant)));
        return payload + "." + Encode(Sign(payload, signingKey ?? Key()));
    }

    public static Grant Verify(string token, string app, string runway, DateTimeOffset now, string signingKey = null)
    {
        // Configuration failures are service failures, not evidence about a pledge.
        string key = signingKey ?? Key();
        ValidateKey(key);
        try
        {
            if (string.IsNullOrWhiteSpace(token) || token.Length > 4096) throw new FormatException();
            var parts = token.Split('.');
            if (parts.Length != 2 || !CryptographicOperations.FixedTimeEquals(Sign(parts[0], key), Decode(parts[1])))
                throw new FormatException();
            var grant = JsonConvert.DeserializeObject<Grant>(Encoding.UTF8.GetString(Decode(parts[0])));
            long time = now.ToUnixTimeSeconds();
            if (grant == null || grant.Purpose != "pledge-payment-lookup-v1" || grant.App != app || grant.Runway != runway ||
                string.IsNullOrWhiteSpace(grant.Organization) || string.IsNullOrWhiteSpace(grant.Contact) ||
                string.IsNullOrWhiteSpace(grant.Pledge) || grant.Issued <= 0 || grant.Issued > time || grant.Expires <= time ||
                grant.Expires <= grant.Issued || grant.Expires - grant.Issued > 7 * 24 * 60 * 60)
                throw new FormatException();
            return grant;
        }
        catch (Exception ex) when (ex is FormatException || ex is JsonException || ex is ArgumentException)
        { throw new UnauthorizedAccessException("Invalid or expired pledge payment link."); }
    }

    public static void ValidatePledge(Grant grant, DonorPledgeDb pledge)
    {
        if (pledge == null || pledge.DonorPledgeID != grant.Pledge || pledge.OrganizationID != grant.Organization ||
            pledge.DonorContactID != grant.Contact || !RecipientEligibility.MatchesRunway(pledge.Runway, grant.Runway) || pledge.BalanceAmount <= 0)
            throw new UnauthorizedAccessException("Invalid or expired pledge payment link.");
    }

    public static string CreateLink(DonorPledgeDb pledge, string app, string runway, DateTimeOffset now, PledgePaymentConfiguration.Settings settings = null)
    {
        string origin = settings?.PublicOrigin ?? Environment.GetEnvironmentVariable("PLEDGE_LINK_PUBLIC_ORIGIN");
        if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri) || uri.Scheme != "https" ||
            uri.AbsolutePath != "/" || uri.Query.Length != 0 || uri.Fragment.Length != 0 || uri.UserInfo.Length != 0)
            throw new InvalidOperationException("PLEDGE_LINK_PUBLIC_ORIGIN must be an HTTPS origin.");
        if (pledge == null || !RecipientEligibility.MatchesRunway(pledge.Runway, runway) || pledge.BalanceAmount <= 0 ||
            string.IsNullOrWhiteSpace(pledge.OrganizationID) || string.IsNullOrWhiteSpace(pledge.DonorContactID) ||
            string.IsNullOrWhiteSpace(pledge.DonorPledgeID)) throw new UnauthorizedAccessException();
        return origin.TrimEnd('/') + "/pledge?data=10000:" + Uri.EscapeDataString(pledge.OrganizationID) + ":" +
            Uri.EscapeDataString(pledge.DonorContactID) + ":" + Uri.EscapeDataString(pledge.DonorPledgeID) + ":" +
            pledge.BalanceAmount.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":us&key=&whitelabel=0";
    }

    private static void ValidateKey(string key)
    {
        if (string.IsNullOrEmpty(key) || Encoding.UTF8.GetByteCount(key) < 32)
            throw new InvalidOperationException("Pledge link signing key is not configured.");
    }
    private static byte[] Sign(string payload, string key)
    {
        ValidateKey(key);
        return HMACSHA256.HashData(Encoding.UTF8.GetBytes(key), Encoding.UTF8.GetBytes(payload));
    }
    private static string Encode(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    private static byte[] Decode(string text)
    {
        text = text.Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(text.PadRight((text.Length + 3) / 4 * 4, '='));
    }
}
