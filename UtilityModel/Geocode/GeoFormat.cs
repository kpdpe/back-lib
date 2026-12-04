using Amazon.Lambda.Core;
using Newtonsoft.Json.Linq;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public class GeoFormat
    {
        public static async Task<Tuple<double, double>?> GetLatLongCoordinateAsync(
            string zipCode,
            string apiKey,
            ILambdaContext context)
        {
            string url =
                $"https://maps.googleapis.com/maps/api/geocode/json?address={zipCode}&key={apiKey}";

            using HttpClient client = new();

            HttpResponseMessage response =
                await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            string json =
                await response.Content.ReadAsStringAsync();

            JObject data =
                JObject.Parse(json);

            JToken? location =
                data["results"]?[0]?["geometry"]?["location"];

            if (location is null)
            {
                return null;
            }

            double? latitude =
                location["lat"]?.Value<double>();

            double? longitude =
                location["lng"]?.Value<double>();

            if (!latitude.HasValue || !longitude.HasValue)
            {
                return null;
            }

            return Tuple.Create(
                latitude.Value,
                longitude.Value);
        }
        public static async Task<Tuple<string?,string?>?> GetTimeZoneAsync(double lat, double lng, string apiKey, ILambdaContext context)
        {
            string timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            string url = $"https://maps.googleapis.com/maps/api/timezone/json?location={lat},{lng}&timestamp={timestamp}&key={apiKey}";

            Tuple<string?, string?>? tplTimeZoneInfo = null;
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JObject data = JObject.Parse(json);

                    if (data == null)
                    {
                        return null;
                    }
                    
                    string? timeZoneId = (string?)data["timeZoneId"];
                    string? timeZoneName = (string?)data["timeZoneName"];
                    tplTimeZoneInfo = Tuple.Create(timeZoneId, timeZoneName);
                }
            }

            return tplTimeZoneInfo;
        }

        public static DateTime Convert(DateTime utcTime, string timeZone, ILambdaContext context)
        {
            TimeZoneInfo targetTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
            return TimeZoneInfo.ConvertTimeFromUtc(utcTime, targetTimeZone);
        }

        public async Task<(double latitude, double longitude)?> GetCoordinates(
            string address,
            string apiKey,
            ILambdaContext context)
        {
            string url =
                $"https://maps.googleapis.com/maps/api/geocode/json?address={Uri.EscapeDataString(address)}&key={apiKey}";

            using var client = new HttpClient();

            string response =
                await client.GetStringAsync(url);

            JObject json =
                JObject.Parse(response);

            JToken? location =
                json["results"]?[0]?["geometry"]?["location"];

            if (location is null)
            {
                return null;
            }

            double? latitude =
                location["lat"]?.Value<double>();

            double? longitude =
                location["lng"]?.Value<double>();

            if (!latitude.HasValue || !longitude.HasValue)
            {
                return null;
            }

            return (latitude.Value, longitude.Value);
        }

        public async Task<string> GetAddressFromCoordinates(
            double latitude,
            double longitude,
            string apiKey,
            ILambdaContext context)
        {
            string url =
                $"https://maps.googleapis.com/maps/api/geocode/json?latlng={latitude},{longitude}&key={apiKey}";

            using var client = new HttpClient();

            string response =
                await client.GetStringAsync(url);

            JObject json =
                JObject.Parse(response);

            return json["results"]?
                       .FirstOrDefault()?["formatted_address"]?
                       .Value<string>()
                   ?? string.Empty;
        }
    }
}
