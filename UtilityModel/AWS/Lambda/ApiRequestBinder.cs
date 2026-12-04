using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ScanPay.Utility.Model
{
    public static class ApiRequestBinder
    {
        public static T Bind<T>(APIGatewayProxyRequest request, ILambdaContext? context = null)
            where T : new()
        {
            T model = DeserializeBody<T>(request);

            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanWrite);

            foreach (var prop in properties)
            {
                var candidateKeys = GetCandidateKeys(prop);

                if (request != null)
                {
                    string? value =
                        GetFirstMatch(request.PathParameters, candidateKeys) ??
                        GetFirstMatch(request.QueryStringParameters, candidateKeys) ??
                        GetFirstHeaderMatch(request.Headers, candidateKeys);

                    if (string.IsNullOrWhiteSpace(value))
                        continue;

                    TrySetProperty(model, prop, value);
                }
            }

            return model;
        }

        private static T DeserializeBody<T>(APIGatewayProxyRequest request)
            where T : new()
        {
            if (string.IsNullOrWhiteSpace(request?.Body))
                return new T();

            try
            {
                return JsonConvert.DeserializeObject<T>(request.Body) ?? new T();
            }
            catch
            {
                return new T();
            }
        }

        private static List<string> GetCandidateKeys(PropertyInfo prop)
        {
            var keys = new List<string>();

            var jsonProp = prop.GetCustomAttribute<JsonPropertyAttribute>();
            if (!string.IsNullOrWhiteSpace(jsonProp?.PropertyName))
            {
                keys.Add(jsonProp.PropertyName);
                keys.Add(jsonProp.PropertyName.Replace("_", "-"));
            }

            keys.Add(prop.Name);
            keys.Add(ToSnakeCase(prop.Name));
            keys.Add(ToKebabCase(prop.Name));
            keys.Add(ToCamelCase(prop.Name));

            return keys
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static string? GetFirstMatch(
            IDictionary<string, string> values,
            IEnumerable<string> keys)
        {
            if (values == null)
                return null;

            foreach (var key in keys)
            {
                foreach (var kvp in values)
                {
                    if (string.Equals(kvp.Key, key, StringComparison.OrdinalIgnoreCase))
                        return kvp.Value;
                }
            }

            return null;
        }

        private static string? GetFirstHeaderMatch(
            IDictionary<string, string> headers,
            IEnumerable<string> keys)
        {
            if (headers == null)
                return null;

            foreach (var key in keys)
            {
                foreach (var kvp in headers)
                {
                    if (string.Equals(kvp.Key, key, StringComparison.OrdinalIgnoreCase))
                        return kvp.Value;
                }
            }

            return null;
        }

        private static void TrySetProperty<T>(T model, PropertyInfo prop, string rawValue)
        {
            try
            {
                if (prop.PropertyType == typeof(string))
                {
                    prop.SetValue(model, rawValue);
                    return;
                }

                if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?))
                {
                    if (bool.TryParse(rawValue, out var boolValue))
                    {
                        prop.SetValue(model, boolValue);
                        return;
                    }

                    if (string.Equals(rawValue, "1", StringComparison.OrdinalIgnoreCase))
                    {
                        prop.SetValue(model, true);
                        return;
                    }

                    if (string.Equals(rawValue, "0", StringComparison.OrdinalIgnoreCase))
                    {
                        prop.SetValue(model, false);
                        return;
                    }

                    return;
                }

                if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                {
                    if (int.TryParse(rawValue, out var intValue))
                    {
                        prop.SetValue(model, intValue);
                    }

                    return;
                }

                if (prop.PropertyType == typeof(long) || prop.PropertyType == typeof(long?))
                {
                    if (long.TryParse(rawValue, out var longValue))
                    {
                        prop.SetValue(model, longValue);
                    }

                    return;
                }

                if (prop.PropertyType == typeof(Guid) || prop.PropertyType == typeof(Guid?))
                {
                    if (Guid.TryParse(rawValue, out var guidValue))
                    {
                        prop.SetValue(model, guidValue);
                    }

                    return;
                }

                if (prop.PropertyType.IsEnum)
                {
                    var enumValue = Enum.Parse(prop.PropertyType, rawValue, true);
                    prop.SetValue(model, enumValue);
                    return;
                }

                var converted = Convert.ChangeType(rawValue, prop.PropertyType);
                prop.SetValue(model, converted);
            }
            catch
            {
                // intentionally swallow conversion failures
            }
        }

        private static string ToSnakeCase(string value)
        {
            SnakeCaseNamingStrategy namingStrategy = new SnakeCaseNamingStrategy();
            return namingStrategy.GetPropertyName(value, false);
        }

        private static string ToKebabCase(string value)
        {
            return string.Concat(
                value.Select((x, i) => i > 0 && char.IsUpper(x) ? "-" + x : x.ToString()))
                .ToLowerInvariant();
        }

        private static string ToCamelCase(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length == 1)
                return value.ToLowerInvariant();

            return char.ToLowerInvariant(value[0]) + value.Substring(1);
        }
    }
}