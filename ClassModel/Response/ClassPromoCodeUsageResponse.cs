using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Class.Model
{
    public class ClassPromoCodeUsageResponse: LambdaResponse
    {
        // id of the nonprofit
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // promo code
        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        // list of sign ups using the promo code
        [JsonProperty("signups")]
        public List<SignupOrderItem> Signups { get; set; } = new List<SignupOrderItem>();

        [JsonProperty("total_attendees")]
        public long TotalAttendees { get; set; } = 0;

        [JsonProperty("total_discount")]
        public decimal TotalDiscount { get; set; } = 0;
    }
}
