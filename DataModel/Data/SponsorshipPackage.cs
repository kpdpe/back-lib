using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SponsorshipPackage
    {
        [JsonProperty("sponsorship_package_id")]
        public string SponsorshipPackageID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_id")]
        public string EventID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_type")]
        public string EventType
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sponsorship_package_type")]
        public string SponsorshipPackageType
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("label")]
        public string Label
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        // Image URL or frontend icon identifier; store image bytes separately.
        [JsonProperty("icon")]
        public string? Icon { get; set; }

        [JsonProperty("description")]
        public string Description
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("price")]
        public decimal Price
        {
            get;
            set;
        } = 0;

        [JsonProperty("quantity_available")]
        public long QuantityAvailable { get; set; } = 0;

        [JsonProperty("quantity_remaining")]
        public long QuantityRemaining { get; set; } = 0;

        [JsonProperty("available")]
        public bool Available
        {
            get;
            set;
        } = false;

        [JsonProperty("included_admissions")]
        public long IncludedAdmissions
        {
            get;
            set;
        } = 0;

        [JsonProperty("included_raffle_bundles")]
        public List<SponsorshipRaffleBundle>? IncludedRaffleBundles { get; set; }

        [JsonProperty("benefits")]
        public List<string> Benefits
        {
            get;
            set;
        } = new List<string>();

        [JsonProperty("collect_organization_name")]
        public bool CollectOrganizationName
        {
            get;
            set;
        } = true;

        [JsonProperty("collect_contact_info")]
        public bool CollectContactInfo
        {
            get;
            set;
        } = true;

        [JsonProperty("collect_logo")]
        public bool CollectLogo
        {
            get;
            set;
        } = false;

        [JsonProperty("require_additional_info")]
        public bool RequireAdditionalInfo
        {
            get;
            set;
        } = false;

        [JsonProperty("display_order")]
        public int DisplayOrder
        {
            get;
            set;
        } = 0;

    }
}
