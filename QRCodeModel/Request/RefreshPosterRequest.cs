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
    public class PosterIDs
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode_id")]
        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode_type")]
        public string QRCodeType { get; set; } = QRCodeTypes.TypeToString(QRCodeTypes.Type.Campaign, null);
    }

    public class RefreshPosterRequest : LambdaRequest
    {
        [JsonProperty("poster_ids")]
        public List<PosterIDs> PosterIDs { get; set; } = new List<PosterIDs>();
    }
}
