using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class OrganizationPersonalization
    {
        [JsonProperty("layouts")]
        public Layouts? PlatformLayouts { get; set; } = null;

        [JsonProperty("brand_themes")]
        public Dictionary<string, BrandTheme> PlatformThemes { get; set; } = new Dictionary<string, BrandTheme>();

        [JsonProperty("notification_emails")]
        public Dictionary<string, NotificationEmail> NotificationEmails { get; set; } = new Dictionary<string, NotificationEmail>();

        [JsonProperty("personalization_settings")]
        public PersonalizationSettings PersonalizationSettings { get; set; } = new PersonalizationSettings();
    }
}
