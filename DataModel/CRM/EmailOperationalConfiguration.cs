using Amazon.Lambda.Core;
using Newtonsoft.Json.Linq;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model;

/// <summary>Email settings live in AppConfig.AppSettings.EmailDelivery, never Lambda deployment variables.</summary>
public static class EmailOperationalConfiguration
{
    private static readonly ConcurrentDictionary<string, (DateTime Until, IReadOnlyDictionary<string,string> Values)> Cache = new();
    private static readonly object Gate = new();

    public static string Required(ILambdaContext context, string name)
    {
        string? value = Get(context, name);
        if (string.IsNullOrWhiteSpace(value)) throw new InvalidOperationException("Missing AppConfigDb email setting: " + name);
        return value;
    }

    public static string? Get(ILambdaContext context, string name)
    {
        if (context == null) throw new InvalidOperationException("Email configuration requires an invoked alias.");
        string app = AWSBaseClass.GetAliasApp(context), environment = AWSBaseClass.GetAlias(context);
        if (app != "gany" || (environment != "dev" && environment != "prod"))
            throw new InvalidOperationException("Email configuration requires a supported environment alias.");
        string key = app + ":" + environment;
        lock (Gate)
        {
            if (!Cache.TryGetValue(key, out var entry) || entry.Until <= DateTime.UtcNow)
            {
                var config = ConfigStore.GetAppConfig(app, environment, context, consistentRead: true);
                var values = Parse(config?.AppSettings);
                entry = (DateTime.UtcNow.AddSeconds(60), values);
                Cache[key] = entry;
            }
            return entry.Values.TryGetValue(name, out var value) ? value : null;
        }
    }

    public static IReadOnlyDictionary<string,string> Parse(string? json)
    {
        var section = string.IsNullOrWhiteSpace(json) ? null : JObject.Parse(json)["EmailDelivery"] as JObject;
        if (section == null) throw new InvalidOperationException("EmailDelivery settings are missing from AppConfigDb.");
        var values = new Dictionary<string,string>(StringComparer.Ordinal);
        foreach (var property in section.Properties())
        {
            if (property.Name.StartsWith("EMAIL_UNSUBSCRIBE_SIGNING_KEY", StringComparison.Ordinal))
                throw new InvalidOperationException("Store a signing secret reference, not a signing key, in AppConfigDb.");
            if (property.Value.Type != JTokenType.String) throw new InvalidOperationException("EmailDelivery setting values must be strings.");
            values[property.Name] = (string)property.Value;
        }
        return values;
    }
}
