using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model;

// Measurement only. No decisions, variants, provider calls or payment mutations.
public static class DonationMeasurement
{
    public const string Table = "DonationMeasurement";
    public const string MetadataKey = "measurement_session_id";
    public static bool PlatformEnabled(string runway, DonationRuntimeSettings? runtime = null) => runtime?.Matches(runway) == true && runtime.PlatformEnabled;
    public static bool Consent(IntakeSettingsDb settings, string runway, DonationRuntimeSettings? runtime = null) => settings != null && (PlatformEnabled(runway,runtime) || settings.Optimization);
    public static bool Enabled(string runway, string organization, string campaign, DonationRuntimeSettings? runtime = null)
    {
        if (runtime?.Matches(runway) != true || !(runtime.MeasurementEnabled || runtime.SessionRegistrationEnabled)) return false;
        string scope = Scope(runway, organization, campaign);
        return PlatformEnabled(runway,runtime) || (Environment.GetEnvironmentVariable("DONATION_MEASUREMENT_SCOPES") ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries).Contains(scope);
    }
    private static async Task<bool> CampaignAllowsMeasurementAsync(IAmazonDynamoDB db, string runway, string campaign, CancellationToken ct, DonationRuntimeSettings runtime)
    {
        var response = await db.GetItemAsync(new GetItemRequest
        {
            TableName = "IntakeSettings",
            Key = new Dictionary<string, AttributeValue> { ["IntakeSettingsID"] = new(campaign) },
            ConsistentRead = true
        }, ct);
        // Use the existing storage converter rather than guessing the Dynamo boolean representation.
        return response.Item != null && response.Item.Count > 0 &&
            Consent(ScanPay.Utility.Model.DbCRUD<IntakeSettingsDb>.FromStorageAttributes(response.Item), runway, runtime);
    }

    public static string Scope(string runway, string organization, string campaign)
    {
        if (runway is not ("dev" or "development" or "prod") ||
            !ValidId(organization) || !ValidId(campaign)) throw new ArgumentException("Invalid measurement scope.");
        return $"{runway}#{organization}#{campaign}";
    }
    private static bool ValidId(string value) => value != null && Regex.IsMatch(value, "^[A-Za-z0-9_-]{1,128}$");
    public static string Session(string value) => Guid.TryParseExact(value, "D", out var id) && id != Guid.Empty
        ? id.ToString("D") : throw new ArgumentException("Invalid measurement session.");
    public static Dictionary<string, AttributeValue> Key(string key) => new() { ["pk"] = new(key) };
    private static AttributeValue Num(long value) => new() { N = value.ToString(CultureInfo.InvariantCulture) };

    public static async Task<bool> RegisterAsync(IAmazonDynamoDB db, string runway, string organization,
        string campaign, string session, DateTimeOffset now, CancellationToken ct, DonationSessionContext? context = null)
    {
        if (context != null && !context.Valid()) return false;
        var runtime = await DonationRuntimeSettings.ReadAsync(db, runway, ct);
        if (!Enabled(runway, organization, campaign, runtime) || !await CampaignAllowsMeasurementAsync(db, runway, campaign, ct, runtime)) return false;
        string scope = Scope(runway, organization, campaign); session = Session(session);
        var row = Key(scope + "#session#" + session);
        row["Kind"] = new("session"); row["Runway"] = new(runway);
        row["OrganizationID"] = new(organization); row["CampaignID"] = new(campaign);
        row["SessionID"] = new(session); row["Currency"] = new("USD");
        if (context != null) row["SessionContext"] = new(VerifiedOutcome.Canonical(context));
        row["CreatedAt"] = Num(now.ToUnixTimeSeconds());
        row["SessionExpiresAt"] = Num(now.AddHours(24).ToUnixTimeSeconds());
        row["expires_at"] = Num(now.AddDays(90).ToUnixTimeSeconds());
        try { await db.PutItemAsync(new PutItemRequest { TableName = Table, Item = row,
            ConditionExpression = "attribute_not_exists(pk)" }, ct); return true; }
        catch (ConditionalCheckFailedException)
        {
            return await ValidSessionAsync(db, scope, session, now, ct);
        }
    }
    private static async Task<bool> ValidSessionAsync(IAmazonDynamoDB db, string scope, string session,
        DateTimeOffset now, CancellationToken ct)
    {
        var row = (await db.GetItemAsync(new GetItemRequest { TableName = Table,
            Key = Key(scope + "#session#" + session), ConsistentRead = true }, ct)).Item;
        var parts = scope.Split('#');
        return row != null && row.TryGetValue("Kind", out var kind) && kind.S == "session" &&
            row.TryGetValue("Runway", out var runway) && runway.S == parts[0] &&
            row.TryGetValue("OrganizationID", out var organization) && organization.S == parts[1] &&
            row.TryGetValue("CampaignID", out var campaign) && campaign.S == parts[2] &&
            row.TryGetValue("SessionID", out var storedSession) && storedSession.S == session &&
            row.TryGetValue("SessionExpiresAt", out var expiry) &&
            long.TryParse(expiry.N, out long seconds) && seconds > now.ToUnixTimeSeconds();
    }
    public static async Task<bool> BindAsync(IAmazonDynamoDB db, string runway, string organization,
        string campaign, string session, string transaction, string method, decimal principal,
        bool recurring, DateTimeOffset now, CancellationToken ct, string processor = "unknown")
    {
        var runtime = await DonationRuntimeSettings.ReadAsync(db, runway, ct);
        if (!Enabled(runway, organization, campaign, runtime) || !await CampaignAllowsMeasurementAsync(db, runway, campaign, ct, runtime)) return false;
        string scope = Scope(runway, organization, campaign); session = Session(session);
        if (!ValidId(transaction) || principal <= 0 || !await ValidSessionAsync(db, scope, session, now, ct)) return false;
        var row = Key(scope + "#payment#" + transaction);
        row["Kind"] = new("payment"); row["Runway"] = new(runway);
        row["OrganizationID"] = new(organization); row["CampaignID"] = new(campaign);
        row["SessionID"] = new(session); row["TransactionID"] = new(transaction);
        row["Method"] = new(method ?? "unknown"); row["Currency"] = new("USD");
        row["Processor"] = new((processor ?? "unknown").Trim().ToLowerInvariant());
        row["Principal"] = new() { N = principal.ToString(CultureInfo.InvariantCulture) };
        row["Recurring"] = new() { BOOL = recurring }; row["CreatedAt"] = Num(now.ToUnixTimeSeconds());
        row["expires_at"] = Num(now.AddDays(90).ToUnixTimeSeconds());
        try { await db.PutItemAsync(new PutItemRequest { TableName = Table, Item = row,
            ConditionExpression = "attribute_not_exists(pk)" }, ct); return true; }
        catch (ConditionalCheckFailedException)
        {
            var stored = (await db.GetItemAsync(new GetItemRequest { TableName = Table, Key = Key(row["pk"].S), ConsistentRead = true }, ct)).Item;
            return stored != null && stored.TryGetValue("SessionID", out var saved) && saved.S == session &&
                stored.TryGetValue("Principal", out var amount) && decimal.TryParse(amount.N, NumberStyles.Number, CultureInfo.InvariantCulture, out var savedAmount) && savedAmount == principal &&
                stored.TryGetValue("Method", out var savedMethod) && savedMethod.S == method &&
                stored.TryGetValue("Processor", out var savedProcessor) && savedProcessor.S == row["Processor"].S &&
                stored.TryGetValue("Recurring", out var savedRecurring) && savedRecurring.BOOL == recurring;
        }
    }

    public sealed record PrincipalResult(decimal? Amount, string Classification);
    // Read-only normalization: never rewrite a transaction, subtract a tip blindly,
    // or treat CLR defaults as evidence that the source stored a currency.
    public static PrincipalResult ResolvePrincipal(Dictionary<string, AttributeValue> row)
    {
        try
        {
            if (!row.TryGetValue("Currency", out var currency) || !string.Equals(currency.S, "usd", StringComparison.OrdinalIgnoreCase))
                return new(null, "currency_unverified");
            if (!row.TryGetValue("GivingRecord", out var json) || string.IsNullOrWhiteSpace(json.S)) return new(null, "giving_record_missing");
            var giving = JsonConvert.DeserializeObject<JObject>(json.S, new JsonSerializerSettings { FloatParseHandling = FloatParseHandling.Decimal });
            if (giving?["amount"]?.Type is not (JTokenType.Integer or JTokenType.Float) ||
                !row.TryGetValue("Amount", out var amount) || !decimal.TryParse(amount.N, NumberStyles.Number, CultureInfo.InvariantCulture, out var top))
                return new(null, "amount_unverified");
            decimal principal = giving["amount"]!.Value<decimal>();
            if (principal <= 0 || decimal.Round(principal, 2) != principal) return new(null, "amount_unverified");
            if (top == principal) return new(principal, "principal_matches");
            if (giving["tip_amount"]?.Type is not (JTokenType.Integer or JTokenType.Float) ||
                giving["payer_cover_amount"]?.Type is not (JTokenType.Integer or JTokenType.Float)) return new(null, "amount_conflict");
            decimal tip = giving["tip_amount"]!.Value<decimal>(), cover = giving["payer_cover_amount"]!.Value<decimal>();
            return tip >= 0 && cover >= 0 && top == principal + tip + cover
                ? new(principal, "legacy_total_in_amount") : new(null, "amount_conflict");
        }
        catch (Exception ex) when (ex is JsonException or FormatException or OverflowException or InvalidCastException)
        { return new(null, "malformed_record"); }
    }
}
