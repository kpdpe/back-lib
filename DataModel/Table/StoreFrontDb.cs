using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("StoreFront")]
    public class StoreFrontDb
    {
        // Immutable provenance of the original creation; absent on historical records.
        public string? CreationSource { get; set; }
        public string? SourceRecommendationID { get; set; }
        public string? SourceJourneyID { get; set; }
        public string? CreatedByUserID { get; set; }

        public bool RequireAdditionalInfo { get; set; } = false;

        [PrimaryKey]
        public string StoreFrontID { get; set; } = DefaultValue.EMPTY_STRING;

        // account owner of the store
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // store-campaign affiliation 
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // !!!place holder in case we chnage out mind about using campaign image
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // !!!placeholder in case we change our mind on using campaign name as store name
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // description for the store
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // date of the store creation
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // state of the store: created -> ready (publish) 
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Running);

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        // qrcode url
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // show on white label
        public bool Display { get; set; } = false;

        // tiny url 
        public string TinyUrlShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = new List<AppliedPromoCode>();

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // url friendly name
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        // code for the class... support UI instead of asking for guuid
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
