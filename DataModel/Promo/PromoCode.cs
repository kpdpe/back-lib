using ScanPay.Utility.Model.AWS;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class PromoCode
    {
        [JsonProperty("promo_code_id")]
        public string PromoCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization id
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // name for the promo code
        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;
        
        // promo code attributes 
        [JsonProperty("code_attributes")]
        public PromoCodeAttributes? CodeAttributes { get; set; } = null;

        // description for the promo code
        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // date created
        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("lastupdate")]
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("display_create_date")]
        public string DisplayCreateDate { get; set; } = DefaultValue.EMPTY_STRING;

        // time box for the promo code - start
        [JsonProperty("start_date")]
        public DateTime? StartDate { get; set; } = null;

        [JsonProperty("display_start_date")]
        public string DisplayStartDate { get; set; } = DefaultValue.EMPTY_STRING;

        // time box for the promo code - end
        [JsonProperty("end_date")]
        public DateTime? EndDate { get; set; } = null;

        [JsonProperty("display_end_date")]
        public string DisplayEndDate { get; set; } = DefaultValue.EMPTY_STRING;

        // how will it be used
        [JsonProperty("usage_type")]
        public string UsageType { get; set; } = PromoCodeUsageType.TypeToString(PromoCodeUsageType.Type.NA);

        // track multiple usage limit when usage type = MultipleUseLimit
        [JsonProperty("usage_limit")]
        public long UsageLimit { get; set; } = 0;

        // track multiple usage limit when usage type = MultipleUseLimit
        [JsonProperty("usage_remaining")]
        public long UsageRemaining { get; set; } = 0;

        // status of the promo code 
        [JsonProperty("status_state")]
        public string StatusState { get; set; } = PromoCodeStatus.StatusToString(PromoCodeStatus.Status.Inactive);

        // runway 
        [JsonProperty("runway")]
        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.NA);

        // type
        [JsonProperty("promo_type")]
        public string Type { get; set; } = PromoCodeType.TypeToString(PromoCodeType.Type.PercentDiscount);

        // category: event, store, raffle,..., etc
        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        // category ids: list of store_id, event_id, or raffle_id where promo code is applicable.  Storewide -> category = organization and null 
        [JsonProperty("category_items")]
        public List<PromoCodeCategoryItem> CategoryItems { get; set; } = new List<PromoCodeCategoryItem>();

        [JsonProperty("category_groups")]
        public List<PromoCodeCategoryGroup> CategoryGroups { get; set; } = new List<PromoCodeCategoryGroup>();
    }
}
