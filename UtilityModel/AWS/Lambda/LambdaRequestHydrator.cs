using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public static class LambdaRequestHydrator
    {
        public static T ApplyProxyFallbacks<T>(
            JObject? rawRequest,
            T? normalizedRequest,
            Dictionary<string, string[]>? aliases = null)
            where T : class, new()
        {
            normalizedRequest ??= new T();

            if (rawRequest is null)
            {
                return normalizedRequest;
            }

            JObject? bodyObject =
                TryReadBodyAsJObject(rawRequest);

            Dictionary<string, string> values =
                BuildProxyValueMap(
                    rawRequest,
                    bodyObject);

            foreach (PropertyInfo property in typeof(T).GetProperties(
                         BindingFlags.Public |
                         BindingFlags.Instance))
            {
                if (!property.CanWrite)
                {
                    continue;
                }

                object? currentValue =
                    property.GetValue(normalizedRequest);

                if (HasValue(
                        currentValue,
                        property.PropertyType))
                {
                    continue;
                }

                // Cross-name fallback is opt-in by DTO semantics, never global.
                var propertyAliases = aliases;
                if (property.IsDefined(typeof(OrganizationIdentityAttribute), true))
                {
                    propertyAliases = aliases is null
                        ? new Dictionary<string, string[]>()
                        : new Dictionary<string, string[]>(aliases);
                    propertyAliases[property.Name] = new[] { "organization_id", "organizationId", "organization-id" };
                }
                string? matchedValue =
                    ResolveValueForProperty(
                        property.Name,
                        values,
                        propertyAliases);

                if (string.IsNullOrWhiteSpace(matchedValue))
                {
                    continue;
                }

                object? convertedValue =
                    ConvertToPropertyType(
                        matchedValue,
                        property.PropertyType);

                if (convertedValue is not null)
                {
                    property.SetValue(
                        normalizedRequest,
                        convertedValue);
                }
            }

            return normalizedRequest;
        }
        private static Dictionary<string, string> BuildProxyValueMap(
            JObject? rawRequest,
            JObject? bodyObject)
        {
            var values = new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);

            if (rawRequest is null)
            {
                return values;
            }

            AddJObject(
                values,
                rawRequest["pathParameters"] as JObject);

            AddJObject(
                values,
                rawRequest["queryStringParameters"] as JObject);

            AddJObject(
                values,
                rawRequest["headers"] as JObject);

            AddJObject(
                values,
                bodyObject);

            AddJObject(
                values,
                rawRequest);

            return values;
        }

        private static void AddJObject(
            Dictionary<string, string> values,
            JObject? source)
        {
            ArgumentNullException.ThrowIfNull(values);

            if (source is null)
            {
                return;
            }

            foreach (JProperty prop in source.Properties())
            {
                if (prop.Value.Type == JTokenType.Null)
                {
                    continue;
                }

                string value =
                    prop.Value.Type == JTokenType.String
                        ? prop.Value.ToString()
                        : prop.Value.ToString(Formatting.None);

                if (string.IsNullOrWhiteSpace(value))
                {
                    continue;
                }

                AddIfMissing(
                    values,
                    prop.Name,
                    value);

                AddIfMissing(
                    values,
                    NormalizeKey(prop.Name),
                    value);
            }
        }

        private static void AddIfMissing(
            Dictionary<string, string> values,
            string key,
            string value)
        {
            if (FormatValue.EmptyValue(key))
                return;

            if (!values.ContainsKey(key))
                values[key] = value;
        }

        private static string? ResolveValueForProperty(
            string propertyName,
            Dictionary<string, string> values,
            Dictionary<string, string[]>? aliases)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(propertyName);
            ArgumentNullException.ThrowIfNull(values);

            var keys = new List<string>
    {
        propertyName,
        NormalizeKey(propertyName),
        ToCamelCase(propertyName),
        ToKebabCase(propertyName)
    };

            if (aliases?.TryGetValue(
                    propertyName,
                    out string[]? aliasKeys) == true &&
                aliasKeys is not null)
            {
                keys.AddRange(aliasKeys);
                keys.AddRange(
                    aliasKeys.Select(NormalizeKey));
            }

            foreach (string key in keys
                .Where(key => !string.IsNullOrWhiteSpace(key))
                .Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if (values.TryGetValue(
                        key,
                        out string? value) &&
                    !string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }

            return null;
        }

        private static JObject? TryReadBodyAsJObject(
            JObject rawRequest)
        {
            string? body =
                rawRequest["body"]?.ToString();

            if (string.IsNullOrWhiteSpace(body))
            {
                return null;
            }

            try
            {
                return JObject.Parse(body);
            }
            catch
            {
                return null;
            }
        }

        private static bool HasValue(
            object? value,
            Type type)
        {
            if (value is null)
            {
                return false;
            }

            Type actualType =
                Nullable.GetUnderlyingType(type) ?? type;

            if (actualType == typeof(string))
            {
                return !string.IsNullOrWhiteSpace(
                    value.ToString());
            }

            if (actualType == typeof(int))
            {
                return (int)value != 0;
            }

            if (actualType == typeof(long))
            {
                return (long)value != 0;
            }

            if (actualType == typeof(decimal))
            {
                return (decimal)value != 0;
            }

            if (actualType == typeof(double))
            {
                return (double)value != 0;
            }

            if (actualType == typeof(bool))
            {
                return true;
            }

            return true;
        }

        private static object? ConvertToPropertyType(string value, Type type)
        {
            Type actualType = Nullable.GetUnderlyingType(type) ?? type;

            try
            {
                if (actualType == typeof(string))
                    return value;

                if (actualType == typeof(int) && int.TryParse(value, out int i))
                    return i;

                if (actualType == typeof(long) && long.TryParse(value, out long l))
                    return l;

                if (actualType == typeof(decimal) && decimal.TryParse(value, out decimal d))
                    return d;

                if (actualType == typeof(double) && double.TryParse(value, out double dbl))
                    return dbl;

                if (actualType == typeof(bool) && bool.TryParse(value, out bool b))
                    return b;

                if (actualType.IsEnum)
                    return Enum.Parse(actualType, value, true);

                return JsonConvert.DeserializeObject(value, actualType);
            }
            catch
            {
                return null;
            }
        }

        private static string NormalizeKey(string value)
        {
            if (FormatValue.EmptyValue(value))
                return value;

            return value
                .Replace("-", "")
                .Replace("_", "")
                .Trim()
                .ToLowerInvariant();
        }

        private static string ToCamelCase(string value)
        {
            if (FormatValue.EmptyValue(value) || value.Length == 1)
                return value.ToLowerInvariant();

            return char.ToLowerInvariant(value[0]) + value.Substring(1);
        }

        private static string ToKebabCase(string value)
        {
            if (FormatValue.EmptyValue(value))
                return value;

            var chars = new List<char>();

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];

                if (char.IsUpper(c) && i > 0)
                    chars.Add('-');

                chars.Add(char.ToLowerInvariant(c));
            }

            return new string(chars.ToArray());
        }
    }
}
