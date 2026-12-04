using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PromoCodeTracking
    {
        [JsonProperty("promo_code_id")]
        public string PromoCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        // name for the promo code
        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        // promo code attributes 
        [JsonProperty("code_attributes")]
        public PromoCodeAttributes CodeAttributes { get; set; } = null;

        [JsonProperty("start_date")]
        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        [JsonProperty("end_date")]
        public DateTime EndDate { get; set; } = DateTime.UtcNow;

        [JsonProperty("used_count")]
        public int UsedCount { get; set; } = 0;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Unused);

        [JsonProperty("discount_claimed")]
        public decimal DiscountClaimed { get; set; } = 0;
    }
}
