using Newtonsoft.Json;
using System;
using System.Security.Cryptography;
using System.Text;

namespace ScanPay.DataModel.Model;

/// <summary>Recipient and tenant are resolved from the internal message, never from unsigned parameters.</summary>
public static class EmailUnsubscribeToken
{
    private sealed record Payload(string MessageID, string Environment, long Expires);
    private static string Encode(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    private static byte[] Decode(string text)
    {
        string padded = text.Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(padded.PadRight((padded.Length + 3) / 4 * 4, '='));
    }
    private static byte[] Secret(string key)
    {
        byte[] bytes = Convert.FromBase64String(key ?? "");
        if (bytes.Length < 32) throw new InvalidOperationException("Unsubscribe signing key requires at least 256 bits.");
        return bytes;
    }
    public static string Create(string messageID, string environment, DateTimeOffset expires, string key)
    {
        if (string.IsNullOrWhiteSpace(messageID)) throw new ArgumentException("Message ID is required.");
        var body = Encode(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new Payload(messageID,
            EmailSendEligibilityService.EnvironmentName(environment), expires.ToUnixTimeSeconds()))));
        return body + "." + Encode(HMACSHA256.HashData(Secret(key), Encoding.UTF8.GetBytes(body)));
    }
    public static string Validate(string token, string environment, DateTimeOffset now, string key)
    {
        if (string.IsNullOrWhiteSpace(token) || token.Length > 2048) throw new FormatException("Invalid unsubscribe token.");
        string[] pieces = token.Split('.');
        if (pieces.Length != 2 || !CryptographicOperations.FixedTimeEquals(Decode(pieces[1]),
            HMACSHA256.HashData(Secret(key), Encoding.UTF8.GetBytes(pieces[0])))) throw new FormatException("Invalid unsubscribe token.");
        var body = JsonConvert.DeserializeObject<Payload>(Encoding.UTF8.GetString(Decode(pieces[0])));
        if (body == null || body.Environment != EmailSendEligibilityService.EnvironmentName(environment) ||
            body.Expires < now.ToUnixTimeSeconds() || string.IsNullOrWhiteSpace(body.MessageID))
            throw new FormatException("Expired or invalid unsubscribe token.");
        return body.MessageID;
    }
}
