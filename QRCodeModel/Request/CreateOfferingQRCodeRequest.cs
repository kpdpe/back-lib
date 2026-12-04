using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class CreateOfferingQRCodeRequest: QRCodeRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("creation_source")]
        public string CreationSource { get; set; }

        [JsonProperty("source_recommendation_id")]
        public string SourceRecommendationID { get; set; }

        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
