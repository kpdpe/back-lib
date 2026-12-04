using Amazon.Lambda.APIGatewayEvents;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace ScanPay.Utility.Model
{
    public static class ApiGatewayRequestHelper
    {
        public static string GetPathParam(
            APIGatewayProxyRequest? request,
            string key,
            string defaultValue = "")
        {

            if (request == null)
                return defaultValue;

            return GetFlexibleValue(
                request.PathParameters,
                key,
                defaultValue);
        }

        public static string GetQueryParam(APIGatewayProxyRequest? request, string key, string defaultValue = "")
        {
            if (request == null)
                return defaultValue;

            return GetFlexibleValue(request.QueryStringParameters, key, defaultValue);
        }

        public static string GetHeader(APIGatewayProxyRequest request, string key, string defaultValue = "")
        {
            if (request?.Headers == null || string.IsNullOrWhiteSpace(key))
                return defaultValue;

            foreach (var kvp in request.Headers)
            {
                if (string.Equals(kvp.Key, key, StringComparison.OrdinalIgnoreCase))
                    return kvp.Value ?? defaultValue;
            }

            return defaultValue;
        }

        public static bool GetBoolPathParam(APIGatewayProxyRequest request, string key, bool defaultValue = false)
        {
            var value = GetPathParam(request, key, "");
            return TryParseBool(value, defaultValue);
        }

        public static bool GetBoolQueryParam(APIGatewayProxyRequest request, string key, bool defaultValue = false)
        {
            var value = GetQueryParam(request, key, "");
            return TryParseBool(value, defaultValue);
        }

        public static int GetIntPathParam(APIGatewayProxyRequest request, string key, int defaultValue = 0)
        {
            var value = GetPathParam(request, key, "");
            return int.TryParse(value, out var result) ? result : defaultValue;
        }

        public static int GetIntQueryParam(APIGatewayProxyRequest request, string key, int defaultValue = 0)
        {
            var value = GetQueryParam(request, key, "");
            return int.TryParse(value, out var result) ? result : defaultValue;
        }

        public static TBody GetBody<TBody>(APIGatewayProxyRequest request)
            where TBody : new()
        {
            if (string.IsNullOrWhiteSpace(request?.Body))
                return new TBody();

            try
            {
                return JsonConvert.DeserializeObject<TBody>(request.Body) ?? new TBody();
            }
            catch
            {
                return new TBody();
            }
        }

        public static string GetCorrelationId(APIGatewayProxyRequest request, string fallback = "")
        {
            var cid = GetHeader(request, "x-correlation-id", "");
            if (!string.IsNullOrWhiteSpace(cid))
                return cid;

            return fallback ?? "";
        }

        private static string GetFlexibleValue(
            IDictionary<string, string> values,
            string key,
            string defaultValue = "")
        {
            if (values == null || string.IsNullOrWhiteSpace(key))
                return defaultValue;

            if (values.TryGetValue(key, out var exact) && !string.IsNullOrWhiteSpace(exact))
                return exact;

            var underscore = key.Replace("-", "_");
            if (values.TryGetValue(underscore, out var underscoreValue) && !string.IsNullOrWhiteSpace(underscoreValue))
                return underscoreValue;

            var hyphen = key.Replace("_", "-");
            if (values.TryGetValue(hyphen, out var hyphenValue) && !string.IsNullOrWhiteSpace(hyphenValue))
                return hyphenValue;

            foreach (var kvp in values)
            {
                if (string.Equals(kvp.Key, key, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(kvp.Key, underscore, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(kvp.Key, hyphen, StringComparison.OrdinalIgnoreCase))
                {
                    return kvp.Value ?? defaultValue;
                }
            }

            return defaultValue;
        }

        private static bool TryParseBool(string value, bool defaultValue)
        {
            if (string.IsNullOrWhiteSpace(value))
                return defaultValue;

            if (bool.TryParse(value, out var result))
                return result;

            if (string.Equals(value, "1", StringComparison.OrdinalIgnoreCase))
                return true;

            if (string.Equals(value, "0", StringComparison.OrdinalIgnoreCase))
                return false;

            if (string.Equals(value, "yes", StringComparison.OrdinalIgnoreCase))
                return true;

            if (string.Equals(value, "no", StringComparison.OrdinalIgnoreCase))
                return false;

            return defaultValue;
        }
    }
}