using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Organization.Model
{
    public class CompleteCreateOrganizationResponse : LambdaResponse
    {
        [JsonProperty("qrcode_url")]
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("poster_url")]
        public string PosterUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_transfer_enabled")]
        public bool BankTransferEnabled { get; set; } = true;

        [JsonProperty("require_upload_determination_letter")]
        public bool RequireUploadDeterminationLetter { get; set; } = false;
    }
}
