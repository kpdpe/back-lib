using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.QRCode.Model
{       
    public class CreatePosterRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode_id")]
        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode_type")]
        public string QRCodeType { get; set; } = QRCodeTypes.TypeToString(QRCodeTypes.Type.Campaign, null);

        [JsonProperty("qrcode_url")]
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sponsored")]
        public bool Sponsored { get; set; } = false;

        [JsonProperty("force_create")]
        public bool ForceCreate { get; set; } = false;

        [JsonProperty("tag_id")]
        public string TagID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
