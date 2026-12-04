using Amazon.Lambda.Core;
using Geocoding;
using GeoTimeZone;                      // Install-Package GeoTimeZone
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using TimeZoneConverter;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Utility.Model
{
    public interface IGeocoderMethods
    {

        // Forward geocode: address → one or more results
        Task<(double Latitude, double Longitude, string formattedAddress)?> GetCoordinatesAsync(string address);

        // find the address for a given latitude and longitude
        Task<string?> GetAddressAsync(double latitude, double longitude);

        Task<(double Latitude, double Longitude, string ianaTimezone)?> GetTimeZoneByZipAsync(string zip);

        // Get local time with time zone for a given latitude and longitude
        DateTime ConvertToLocalTime(string timezone, DateTime utc);

        // Get the time zone for a given latitude and longitude
        string GetTimeZone(double latitude, double longitude);

    }

    /// <summary>
    /// This is an abstract class for geocoding services. It provides a common interface for different geocoding implementations.
    /// </summary>
    public abstract class Geocoder : IGeocoderMethods
    {
        private class ZippopotamResult
        {
            public string PostCode { get; set; } = "";
            public string Country { get; set; } = "";
            public Place[]? Places { get; set; }
        }

        private class Place
        {
            [JsonPropertyName("place name")]
            public string Name { get; set; } = "";
            public string Latitude { get; set; } = "";
            public string Longitude { get; set; } = "";
        }

        public enum Type
        {
            MapQuest = 0,
            Google = 1,
            Geoapify = 2
        }

        protected ILambdaContext? Context { get; set; } = null;

        public Geocoder(ILambdaContext? context)
        {
            Context = context;
        }

        protected Geocoder()
        {
            Context = null;
        }

        public abstract string GetKey();

        // Method factory to create a geocoder instance based on the type
        public static Geocoder Create(Type type, ILambdaContext context)
        {
            return type switch
            {
                Type.MapQuest => new MapQuestGeocoderImpl(context),
                Type.Geoapify => new GeoapifyGeocoderImpl(context),
                _ => throw ResponseStatusFactory.BadRequest("Invalid Geocoder type specified.")
            };
        }

        public abstract Task<(double Latitude, double Longitude, string formattedAddress)?> GetCoordinatesAsync(string address);

        public abstract Task<string?> GetAddressAsync(double latitude, double longitude);

        // IANA time zone lookup based on latitude and longitude
        public string GetTimeZone(double latitude, double longitude)
        {
            if (latitude == 0 && longitude == 0)
            {
                return "UTC"; // default to UTC if coordinates are not provided
            }

            return TimeZoneLookup.GetTimeZone(latitude, longitude).Result;

        }

        public DateTime ConvertToLocalTime(string ianaZone, DateTime utc)
        {
            DateTime localTime = DateTime.MinValue;

            if (FormatValue.IsNull(ianaZone))
            {
                throw ResponseStatusFactory.BadRequest("Invalid ianaZone specified.");
            }

            string windowsZone = TZConvert.IanaToWindows(ianaZone);

            if (FormatValue.NotEmptyValue(windowsZone))
            {
                TimeZoneInfo tzInfo = TimeZoneInfo.FindSystemTimeZoneById(windowsZone);
                if (FormatValue.NotNull(tzInfo))
                {
                    localTime = TimeZoneInfo.ConvertTimeFromUtc(utc, tzInfo);
                }
                else 
                {
                    throw ResponseStatusFactory.BadRequest($"Time zone '{ianaZone}' not found.");
                }
            }

            return localTime;
        }

        public async Task<(
            double Latitude,
            double Longitude,
            string ianaTimezone)?> GetTimeZoneByZipAsync(
            string zip)
        {
            if (string.IsNullOrWhiteSpace(zip))
            {
                throw ResponseStatusFactory.BadRequest(
                    "Invalid ZIP code specified.");
            }

            using var httpClient = new HttpClient();

            string zipUrl =
                $"http://api.zippopotam.us/us/{zip}";

            using HttpResponseMessage zipResponse =
                await httpClient.GetAsync(zipUrl);

            if (!zipResponse.IsSuccessStatusCode)
            {
                throw ResponseStatusFactory.BadRequest(
                    $"ZIP lookup failed: {zipResponse.StatusCode}");
            }

            await using Stream zipStream =
                await zipResponse.Content.ReadAsStreamAsync();

            ZippopotamResult? zipData =
                await JsonSerializer.DeserializeAsync<ZippopotamResult>(
                    zipStream);

            if (zipData?.Places is not { Length: > 0 } places)
            {
                throw ResponseStatusFactory.BadRequest(
                    "No places found for that ZIP.");
            }

            if (!double.TryParse(
                    places[0].Latitude,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double latitude) ||
                !double.TryParse(
                    places[0].Longitude,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double longitude))
            {
                throw ResponseStatusFactory.BadRequest(
                    "Invalid coordinates returned for that ZIP.");
            }

            string ianaTimeZone =
                GetTimeZone(
                    latitude,
                    longitude);

            return (
                latitude,
                longitude,
                ianaTimeZone);
        }
    }
}
