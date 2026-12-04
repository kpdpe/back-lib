using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ApplicationFee
    {
        [JsonProperty("processor")]
        public string Processor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("method")]
        public string Method { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card_brand")]
        public string CardBrand { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processor_fee_structure")]
        public FeeStructure? ProcessorFeeStructure { get; set; } = null;

        [JsonProperty("processor_fee")]
        public decimal ProcessorFee { get; set; } = 0;

        [JsonProperty("platform_fee_structure")]
        public FeeStructure? PlatformFeeStructure { get; set; } = null;

        [JsonProperty("currency")]
        public string Currency { get; set; } = "";

        // Nullable distinguishes legacy snapshots from explicitly recorded zero fees.
        [JsonProperty("original_platform_fee")]
        public decimal? OriginalPlatformFee { get; set; }

        [JsonProperty("platform_fee_promo_discount_amount")]
        public decimal? PlatformFeePromoDiscountAmount { get; set; }

        [JsonProperty("platform_fee")]
        public decimal PlatformFee { get; set; } = 0;

        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; } = 0;

        [JsonProperty("fee_amount")]
        public decimal FeeAmount { get; set; } = 0;

        [JsonProperty("markup_fee_amount")]
        public decimal MarkupFeeAmount { get; set; } = 0;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("note")]
        public string Note { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("discount_fee_amount")]
        public decimal DiscountedFeeAmount { get; set; } = 0;

        // Persist with the transaction's ApplicationFee for audit and retry reuse.
        [JsonProperty("platform_fee_promo_benefit")]
        public PromoCodeBenefit? PlatformFeePromoBenefit { get; set; }
    }
}
