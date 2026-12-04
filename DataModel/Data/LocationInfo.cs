using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class LocationInfo
    {
        [JsonProperty("latitude")]
        public double Latitude { get; set; } = 0.0;

        [JsonProperty("longitude")]
        public double Longitude { get; set; } = 0.0;
    }
}
