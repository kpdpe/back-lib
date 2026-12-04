using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.QRCode.Model
{
    public class CreateCampaignSponsorQRCodeResponse : CreateQRCodeResponse
    {
        [JsonProperty("sponsor_qrcode_id")]
        public string SponsorQRCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_qrcode_id")]
        public string CampaignQRCodeID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
