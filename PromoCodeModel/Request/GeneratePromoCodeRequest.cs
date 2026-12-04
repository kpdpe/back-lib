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
    public class GeneratePromoCodeRequest
    {
        [JsonProperty("promo_code_category")]
        public string Category { get; set; } = PromoCodeCategory.CategoryToString(PromoCodeCategory.Category.NA);

        [JsonProperty("percent")]
        public int Percent { get; set; } = 0;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("count")]
        public int Count { get; set; } = 0;

        [JsonProperty("free_count")]
        public int FreeCount { get; set; } = 0;

        [JsonProperty("count_limit")]
        public int CountLimit { get; set; } = 0;

    }
}
