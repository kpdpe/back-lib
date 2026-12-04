using Amazon.Lambda.Core;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Utility.Model
{
    public class GeoapifyGeocoderImpl : Geocoder
    {
        private static readonly HttpClient _http = new HttpClient();

        public GeoapifyGeocoderImpl(ILambdaContext context)
            : base(context)
        {
        }

        public override string GetKey()
        {
            return "2e3dd1585f2e4512b133f8f2264d9f69";
        }

        public override async Task<(double Latitude, double Longitude, string formattedAddress)?>
            GetCoordinatesAsync(string address)
        {
            if (FormatValue.IsNull(address))
            {
                throw ResponseStatusFactory.BadRequest("Invalid address specified.");
            }

            string key = GetKey();

            if (FormatValue.IsNull(key))
            {
                throw ResponseStatusFactory.BadRequest("Geoapify API key is missing.");
            }

            string url =
                $"https://api.geoapify.com/v1/geocode/search" +
                $"?text={Uri.EscapeDataString(address)}" +
                $"&format=json" +
                $"&limit=1" +
                $"&apiKey={Uri.EscapeDataString(key)}";

            using HttpResponseMessage response = await _http.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                throw ResponseStatusFactory.BadRequest(
                    $"Geoapify geocode failed: {response.StatusCode}");
            }

            string json = await response.Content.ReadAsStringAsync();

            GeoapifySearchResponse? data =
                JsonConvert.DeserializeObject<GeoapifySearchResponse>(json);

            if (data == null)
            {
                return null;
            }

            GeoapifyResult? result = data?.Results?.FirstOrDefault();

            if (result == null)
            {
                throw ResponseStatusFactory.BadRequest(
                    "No Geoapify geocoding results found.");
            }

            return (
                result.Lat,
                result.Lon,
                result.Formatted
            );
        }

        public override async Task<string?> GetAddressAsync(
            double latitude,
            double longitude)
        {
            string key = GetKey();

            if (FormatValue.IsNull(key))
            {
                throw ResponseStatusFactory.BadRequest(
                    "Geoapify API key is missing.");
            }

            string url =
                $"https://api.geoapify.com/v1/geocode/reverse" +
                $"?lat={latitude}" +
                $"&lon={longitude}" +
                $"&format=json" +
                $"&limit=1" +
                $"&apiKey={Uri.EscapeDataString(key)}";

            using HttpResponseMessage response =
                await _http.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                throw ResponseStatusFactory.BadRequest(
                    $"Geoapify reverse geocode failed: {response.StatusCode}");
            }

            string json = await response.Content.ReadAsStringAsync();

            GeoapifySearchResponse? data =
                JsonConvert.DeserializeObject<GeoapifySearchResponse>(json);

            GeoapifyResult? result =
                data?.Results?.FirstOrDefault();

            if (result == null)
            {
                throw ResponseStatusFactory.BadRequest(
                    "No Geoapify reverse geocoding results found.");
            }

            return result.Formatted;
        }

        private class GeoapifySearchResponse
        {
            [JsonProperty("results")]
            public List<GeoapifyResult>? Results { get; set; }
        }

        private class GeoapifyResult
        {
            [JsonProperty("lat")]
            public double Lat { get; set; }

            [JsonProperty("lon")]
            public double Lon { get; set; }

            [JsonProperty("formatted")]
            public string Formatted { get; set; } = "";
        }
    }
}
