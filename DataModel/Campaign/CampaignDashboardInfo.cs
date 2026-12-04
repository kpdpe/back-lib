using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CampaignDashboardInfo
    {
        // making it backward caompatible

        // organization 
        [JsonProperty("organization")]
        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_display_name")]
        public string OrganizationDisplayName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_logo")]
        public string OrganizationLogoImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_status")]
        public string OrganizationStatus { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("selected_campaign")]
        public CampaignInfo? SelectedCampaign { get; set; } = null;

        [JsonProperty("open_campaigns")]
        public List<CampaignInfo>? OpenCampaigns { get; set; } = null;

        [JsonProperty("bulletin_items")]
        public List<BulletinItem>? BulletinItems { get; set; } = null;

        [JsonProperty("account_type")]
        public string Type { get; set; } = AccountType.TypeToString(AccountType.Type.Organization);

        // individual
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("individual_campaigns")]
        public List<CampaignInfo>? IndividualCampaigns { get; set; } = null;

        [JsonProperty("individual_imageurl")]
        public string IndividualImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("individual")]
        public string Individual { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("selected_individual_campaign")]
        public CampaignInfo? SelectedIndividualCampaign { get; set; } = null;

        [JsonProperty("storefronts")]
        public List<StoreFront> StoreFronts { get; set; } = new List<StoreFront>();

        [JsonProperty("classes")]
        public List<Class> Classes { get; set; } = new List<Class>();

        [JsonProperty("communities")]
        public List<Community> Communities { get; set; } = new List<Community>();

        //!TODO other available services -- remove later
        [JsonProperty("available_services")]
        public List<KeyValuePair<string, bool>>? AvailableServices { get; set; } = null;

        [JsonProperty("available_service_info")]
        public List<ServiceInfo>? AvailableServiceInfoList { get; set; } = null;

        [JsonProperty("contact_list_short_code")]
        public string ContactListShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("referral_short_code")]
        public string ReferralShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        // DEPRECATE - remove later... consolidate into personalization settings 
        [JsonProperty("brand_theme")]
        public BrandTheme? BrandTheme { get; set; } = null;


        [JsonProperty("personalization_settings")]
        public PersonalizationSettings PersonalizationSettings { get; set; } = new(); 
    }
}