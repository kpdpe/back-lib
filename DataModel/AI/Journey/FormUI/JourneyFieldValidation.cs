using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class JourneyFieldValidation
    {
        [JsonProperty("min")]
        public decimal? Min { get; set; }

        [JsonProperty("max")]
        public decimal? Max { get; set; }

        [JsonProperty("min_length")]
        public int? MinLength { get; set; }

        [JsonProperty("max_length")]
        public int? MaxLength { get; set; }

        [JsonProperty("pattern")]
        public string Pattern { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("error_message")]
        public string ErrorMessage { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
