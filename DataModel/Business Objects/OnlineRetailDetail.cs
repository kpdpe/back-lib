using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class OnlineRetailDetail
    {
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("purchase_date")]
        public DateTime PurchaseDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("purchase_amount")]
        public decimal PurchaseAmount { get; set; } = 0;
    }
}
