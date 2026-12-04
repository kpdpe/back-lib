using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.PromoCode.Model
{
    public class ValidateCodeRequest : LambdaRequest
    {
        // id of the nonprofit
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // store, event, raffle, auction, or organization
        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        // storefront_id, event_id, raffle_id, auction_id,...,etc 
        [JsonProperty("category_ids")]
        public List<string> CategoryIDs { get; set; } = new List<string>();

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
