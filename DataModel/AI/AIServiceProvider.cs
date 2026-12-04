using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{

    public class AIServiceProvider: ServiceProvider
    {
        [JsonProperty("language_model")]
        public string Model { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_model")]
        public string ImageModel { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
