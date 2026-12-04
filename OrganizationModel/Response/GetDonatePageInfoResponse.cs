using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class GetDonatePageInfoResponse : LambdaResponse
    {
        [JsonProperty("organization")]
        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign")]
        public string Campaign { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("base64_log")]
        public string Base64Logo { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("logo_url")]
        public string LogoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("frequency_options")]
        public List<string> FrequencyOptions { get; set; } = new List<string>();

        [JsonProperty("payment_sources")]
        public List<PaymentSource> PaymentSourceOptions { get; set; } = new List<PaymentSource>();
    }
}
