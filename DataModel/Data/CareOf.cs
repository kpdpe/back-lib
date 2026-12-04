using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.DataModel.Model
{
    public class CareOf
    {
        [JsonProperty("first_name")]
        public string Firstname { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_name")]
        public string Lastname { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("address")]
        public Address? Address { get; set; } = null;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image")]
        public string Image { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("user_name")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
