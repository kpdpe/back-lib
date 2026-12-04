using Amazon.Lambda.APIGatewayEvents;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public static class RequestMapper
    {
        public static T Map<T>(
            APIGatewayProxyRequest? apiRequest)
            where T : new()
        {
            if (apiRequest is null)
            {
                return new T();
            }

            T request = new();

            // 1. Deserialize body
            try
            {
                if (!string.IsNullOrWhiteSpace(apiRequest.Body))
                {
                    request =
                        JsonConvert.DeserializeObject<T>(apiRequest.Body)
                        ?? new T();
                }
            }
            catch
            {
                request = new T();
            }

            // 2. Merge path parameters
            ApplyDictionaryToObject(
                request,
                apiRequest.PathParameters);

            // 3. Merge query parameters
            ApplyDictionaryToObject(
                request,
                apiRequest.QueryStringParameters);

            return request;
        }

        private static void ApplyDictionaryToObject<T>(T target, IDictionary<string, string> source)
        {
            if (target == null || source == null)
                return;

            var props = typeof(T).GetProperties();

            foreach (var prop in props)
            {
                if (!prop.CanWrite)
                    continue;

                // Match by JsonProperty OR property name
                string key = GetJsonPropertyName(prop);

                if (!source.TryGetValue(key, out string? value))
                    continue;

                if (string.IsNullOrWhiteSpace(value))
                    continue;

                try
                {
                    object? convertedValue = ConvertValue(value, prop.PropertyType);

                    // only overwrite if current value is empty/default
                    object? currentValue = prop.GetValue(target);
                    if (currentValue == null)
                    {
                        prop.SetValue(target, convertedValue);
                    }
                }
                catch
                {
                    // swallow conversion errors safely
                }
            }
        }

        private static string GetJsonPropertyName(
            PropertyInfo prop)
        {
            ArgumentNullException.ThrowIfNull(prop);

            JsonPropertyAttribute? attribute =
                prop.GetCustomAttribute<JsonPropertyAttribute>(inherit: true);

            return attribute?.PropertyName ?? prop.Name;
        }

        private static object? ConvertValue(string value, Type targetType)
        {
            if (targetType == typeof(string))
                return value;

            if (targetType == typeof(int) || targetType == typeof(int?))
                return int.TryParse(value, out var i) ? i : 0;

            if (targetType == typeof(double) || targetType == typeof(double?))
                return double.TryParse(value, out var d) ? d : 0;

            if (targetType == typeof(bool) || targetType == typeof(bool?))
                return bool.TryParse(value, out var b) && b;

            if (targetType == typeof(DateTime) || targetType == typeof(DateTime?))
                return DateTime.TryParse(value, out var dt) ? dt : DateTime.MinValue;

            // fallback
            return JsonConvert.DeserializeObject(value, targetType);
        }

        private static bool IsDefaultOrEmpty(object value)
        {
            if (value == null)
                return true;

            if (value is string s)
                return string.IsNullOrWhiteSpace(s);

            if (value is int i)
                return i == 0;

            if (value is double d)
                return d == 0;

            if (value is DateTime dt)
                return dt == default;

            return false;
        }
    }
}
