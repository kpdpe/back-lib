using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    [Alias("PromoCode")]
    public class PromoCodeDb
    {
        [PrimaryKey]
        public string PromoCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization id
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // name for the promo code
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        // promo code attributes
        public PromoCodeAttributes? CodeAttributes { get; set; } = null;

        // description for the promo code
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // date created
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // time box for the promo code - start
        public DateTime? StartDate { get; set; } = null;

        // time box for the promo code - end
        public DateTime? EndDate { get; set; } = null;

        // how will it be used
        public string UsageType { get; set; } = PromoCodeUsageType.TypeToString(PromoCodeUsageType.Type.NA);

        // track multiple usage limit when usage type = MultipleUseLimit
        public long UsageLimit { get; set; } = 0;

        public long UsageRemaining { get; set; } = 0;

        // status of the promo code 
        public string StatusState { get; set; } = PromoCodeStatus.StatusToString(PromoCodeStatus.Status.NA);

        // runway 
        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.NA);

        // category
        public string Category { get; set; } = PromoCodeCategory.CategoryToString(PromoCodeCategory.Category.NA);

        // category id: store_id, event_id, or raffle_id
        public List<PromoCodeCategoryItem> CategoryItems { get; set; } = new List<PromoCodeCategoryItem>();

        // categries
        public List<PromoCodeCategoryGroup> CategoryGroups { get; set; } = new List<PromoCodeCategoryGroup>();

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        // Type
        public string Type { get; set; } = PromoCodeType.TypeToString(PromoCodeType.Type.PercentDiscount);


    }
}
