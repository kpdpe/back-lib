using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Organization.Model
{
    public class GetOnlineRetailResponse
    {
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("purchase_amount")]
        public decimal PurchaseAmount { get; set; } = 0;

        [JsonProperty("purchase_date")]
        public DateTime PurchaseDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("qrcode_id")]
        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
