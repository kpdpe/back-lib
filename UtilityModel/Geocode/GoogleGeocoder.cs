using Amazon.Lambda.Core;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public class GoogleGeocoderImpl: Geocoder
    {
        private readonly string _apiKey = "";
        private const string _baseUrl = "https://maps.googleapis.com/maps/api/geocode/json";

        // force explicit creation of this class
        protected GoogleGeocoderImpl() 
        {
        }

        public GoogleGeocoderImpl(ILambdaContext context)
            : base(context) 
        { 
        }

        public override string GetKey() 
        {
            return _apiKey;
        }

        public override Task<(double Latitude, double Longitude, string formattedAddress)?> GetCoordinatesAsync(string address)
        {
            throw new NotImplementedException();
        }

        public override Task<string?> GetAddressAsync(double latitude, double longitude)
        {
            throw new NotImplementedException();
        }

    }
}
