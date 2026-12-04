using Amazon.Lambda.Core;
using Geocoding;
using Geocoding.MapQuest;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Utility.Model
{
    public class MapQuestGeocoderImpl : Geocoder
    {
        private static IGeocoder? _geoCoder = null;

        // force explicit creation of this class
        protected MapQuestGeocoderImpl()
        {
        }

        public MapQuestGeocoderImpl(ILambdaContext context)
            : base(context)
        {
        }

        public override string GetKey()
        {
            //!TODO: move it to config settings or environment variable in production
            return "Tz7QG2DH1fJNhilFHB6y7oc1ffvaO9Ar";
        }

        protected IGeocoder GetInstance(ILambdaContext? context)
        {
            if (_geoCoder == null)
            {
                _geoCoder = new MapQuestGeocoder(GetKey());
            }

            return _geoCoder;
        }


        public override async Task<string?> GetAddressAsync(double latitude, double longitude)
        {
            string formattedAddress = "";

            IGeocoder geocoder = GetInstance(Context);
            if (FormatValue.NotNull(geocoder))
            {
                var results = await geocoder.ReverseGeocodeAsync(latitude, longitude);

                // 4) Take the first (best) result
                var first = results.FirstOrDefault();
                if (first != null)
                {
                    formattedAddress = first.FormattedAddress;
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest($"No address found for lat/long coordinates: {latitude}/{longitude}.");
                }
            }

            return formattedAddress;
        }

        public async override Task<(double Latitude, double Longitude, string formattedAddress)?> GetCoordinatesAsync(string address)
        {
            string formattedAddress = "";
            double lat = 0, lng = 0;
            if (FormatValue.EmptyValue(address))
            {
                throw ResponseStatusFactory.BadRequest("Address must be provided");
            }

            IGeocoder geocoder = GetInstance(Context);
            if (FormatValue.NotNull(geocoder))
            {
                var results = await geocoder.GeocodeAsync(address);
                var first = results.FirstOrDefault();
                if (first != null)
                {
                    formattedAddress = first.FormattedAddress;
                    lat = first.Coordinates.Latitude;
                    lng = first.Coordinates.Longitude;
                }
                else 
                {
                    return null;
                }
            }

            return (lat, lng, formattedAddress);
        }
    }
}
