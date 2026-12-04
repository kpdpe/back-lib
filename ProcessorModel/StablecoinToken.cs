using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Processor.Model
{
    public class StablecoinToken: StripeToken
    {
        [JsonProperty("coin_address")]
        public string Address { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("network")]
        public string Network { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token_currency")]
        public string TokenCurrency { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
