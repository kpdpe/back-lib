using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Processor.Model
{
    public class AddCardResponse : LambdaResponse
    {
        [JsonProperty("customer_id")]
        public string CustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card_id")]
        public string CardID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processor_name")]
        public string ProcessorName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processor_id")]
        public string ProcessorID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
