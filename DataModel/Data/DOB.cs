using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class DOB
    {
        [JsonProperty("day")]
        public long Day { get; set; } = 0;

        [JsonProperty("month")]
        public long Month { get; set; } = 0;

        [JsonProperty("year")]
        public long Year { get; set; } = 0;
    }
}
