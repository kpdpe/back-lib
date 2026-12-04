using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class NumberToID
    {
        [JsonProperty("number")]
        public string Number { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("id")]
        public string ID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("id_type")]
        public string IDType { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
