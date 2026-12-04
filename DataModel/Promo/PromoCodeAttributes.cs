using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PromoCodeAttributes
    {
        // Absent on legacy promos. Only explicitly targeted promos create benefits.
        [JsonProperty("discount_target")]
        public string? DiscountTarget { get; set; }

        [JsonProperty("benefit_duration_days")]
        public int? BenefitDurationDays { get; set; }

        // cagtegory: subscription, event, ticket type, store, raffle, auction
        [JsonProperty("promo_code_category")]
        public string Category { get; set; } = PromoCodeCategory.CategoryToString(PromoCodeCategory.Category.NA);

        // % discount
        [JsonProperty("percent_discount")]
        public int PercentDiscount { get; set; } = 0;

        // x dollar off
        [JsonProperty("amount_discount")]
        public decimal FixedAmountDiscount { get; set; } = 0;

        // buy one get one (BOGO) -> count=1 and free_count=1
        // buy one get 2nd 50% -> count=1 and percent=50
        [JsonProperty("count")]
        public int Count { get; set; } = 0;

        // free count
        [JsonProperty("free_count")]
        public int FreeCount { get; set; } = 0;

        // first 50 get 30% off -> count_limit=50 and percent discount = 30 
        [JsonProperty("count_limit")]
        public int CountLimit { get; set; } = 0;
    }
}
