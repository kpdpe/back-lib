using Amazon.Lambda.Core;
using Newtonsoft.Json.Linq;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model;

/// <summary>Alias-scoped AppConfig engagement control. No environment-variable fallback.</summary>
public static class EmailEngagementSettings
{
    private static readonly EmailEngagementSettingsReader Reader = new(
        (app, environment, context) => ConfigStore.GetAppConfig(app, environment, context, consistentRead: true)?.AppSettings);

    public static bool IsEnabled(ILambdaContext context) => Reader.IsEnabled(context);

    public static bool Parse(string? json)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(json)) return false;
            var application = JObject.Parse(json)["application_settings"];
            if (application?.Type == JTokenType.String) application = JObject.Parse(application.Value<string>()!);
            var flag = (application as JObject)?["email"]?["engagement_tracking_enabled"];
            return flag?.Type == JTokenType.Boolean && flag.Value<bool>();
        }
        catch (Exception ex) when (ex is Newtonsoft.Json.JsonException || ex is InvalidOperationException || ex is ArgumentException)
        { return false; }
    }
}

/// <summary>Short-lived, per-app/environment cache; expired successes are never served after a read failure.</summary>
public sealed class EmailEngagementSettingsReader
{
    private readonly Func<string, string, ILambdaContext, string?> read;
    private readonly Func<DateTimeOffset> clock;
    private readonly object gate = new();
    private readonly Dictionary<string, (bool Enabled, DateTimeOffset Expires)> cache = new(StringComparer.Ordinal);

    public EmailEngagementSettingsReader(Func<string, string, ILambdaContext, string?> read,
        Func<DateTimeOffset>? clock = null)
    { this.read = read; this.clock = clock ?? (() => DateTimeOffset.UtcNow); }

    public bool IsEnabled(ILambdaContext context)
    {
        // Never infer DEV from an unqualified or numeric-version invocation.
        var arn = context?.InvokedFunctionArn?.Split(':');
        if (arn?.Length != 8) return false;
        var scope = arn[7].Split('_');
        if (scope.Length != 2 || string.IsNullOrWhiteSpace(scope[0]) || (scope[1] != "dev" && scope[1] != "prod")) return false;
        var key = scope[0] + "/" + scope[1];
        lock (gate)
        {
            var now = clock();
            if (cache.TryGetValue(key, out var entry) && now < entry.Expires) return entry.Enabled;
            bool enabled = false;
            int seconds = 60;
            try { enabled = EmailEngagementSettings.Parse(read(scope[0], scope[1], context!)); }
            catch (Exception)
            {
                seconds = 5;
                context?.Logger?.LogLine("Email engagement AppConfig unavailable; tracking disabled.");
            }
            cache[key] = (enabled, clock().AddSeconds(seconds));
            return enabled;
        }
    }
}
