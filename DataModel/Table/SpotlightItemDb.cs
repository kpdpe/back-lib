using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ScanPay.DataModel.Model;

namespace ScanPay.DataModel.Model
{
    [Alias("SpotlightItem")]
    public class SpotlightItemDb
    {
        [PrimaryKey]
        public string SpotlightItemID { get; set; } = DefaultValue.EMPTY_STRING;

        // create date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last update
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // campaign id
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign name
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        // description of the cause
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // cause image
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // cause video
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // donate now url
        public string DonateNowUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // learn more url
        public string LearnMoreUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // QRCode url
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // type of the cause - disaster, organization, etc
        public string Type { get; set; } = SpotlightItemType.TypeToString(SpotlightItemType.Type.Cause);

        // status - created, running, expired
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

        // headline message
        public string HeadlineMessage { get; set; } = "Please support!";

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // organization name 
        public string OrganizationName { get; set; } = DefaultValue.EMPTY_STRING;

        // organization id when the spotlight represents a nonprofit profile.
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // nonprofit profile fields used by the public spotlight page.
        public string Mission { get; set; } = DefaultValue.EMPTY_STRING;

        public string Summary { get; set; } = DefaultValue.EMPTY_STRING;

        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        public string Stage { get; set; } = DefaultValue.EMPTY_STRING;

        public string Location { get; set; } = DefaultValue.EMPTY_STRING;

        public string LogoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string FeaturedCampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        public List<string> ImpactHighlights { get; set; } = new List<string>();

        public bool Featured { get; set; } = false;

        public int SortOrder { get; set; } = 0;

        // community id - this is the community that the spotlight item is associated with... default to master/platform account.
        public string CommunityID { get; set; } = AppConfigSettings.MASTER_ACCOUNT_ID;

        // platform, organization, or individual
        public string CommunityType { get; set; } = DataModel.Model.CommunityType.TypeToString(Model.CommunityType.Type.Organization);
    }
}
