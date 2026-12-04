using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PersonalizationSettings
    {
        [JsonProperty("custom_brand_themes")]
        public Dictionary<string, BrandTheme> CustomBrandThemes { get; set; } = new Dictionary<string, BrandTheme>();

        [JsonProperty("custom_notification_emails")]
        public Dictionary<string, CustomizeNotificationEmail> CustomNotificationEmails { get; set; } = new Dictionary<string, CustomizeNotificationEmail>();

        [JsonProperty("footer_columns")]
        public Dictionary<string, FooterColumn> FooterColumns { get; set; } = new Dictionary<string, FooterColumn>();

        [JsonProperty("selected_theme")]
        public BrandTheme? SelectedTheme { get; set; } = null;

        [JsonProperty("selected_page_layout")]
        public string SelectedPageLayout { get; set; } = "Default";

        [JsonProperty("selected_content_layout")]
        public string SelectedContentLayout { get; set; } = "Default";

        [JsonProperty("selected_contact_layout")]
        public string SelectedContactLayout { get; set; } = "Default";

        [JsonProperty("selected_footer_layout")]
        public string SelectedFooterLayout { get; set; } = "Default";

        [JsonProperty("image_banner_url")]
        public string ImageBannerUrl { get; set; } = "Default";
    }
}
