using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SubscriptionPromoCode
    {
        [JsonProperty("promo_code_id")]
        public string PromoCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("code_attributes")]
        public PromoCodeAttributes? CodeAttributes { get; set; } = null;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Unused);

        [JsonProperty("use_start_date")]
        public DateTime? UseStartDate { get; set; } = null;

        [JsonProperty("use_end_date")]
        public DateTime? UseEndDate { get; set; } = null;

        [JsonProperty("used_count")]
        public int UsedCount { get; set; } = 0;

        [JsonProperty("discount_claimed")]
        public decimal DiscountClaimed { get; set; } = 0;
    }
}
