using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class BrandTheme
    {
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("header_background_color")]
        public string HeaderBackgroundColor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("header_text_color")]
        public string HeaderTextColor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("accent_background_color")]
        public string AccentBackgroundColor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("active_button_background_color")]
        public string ActiveButtonBackgroundColor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("inactive_button_text_color")]
        public string InactiveButtonTextColor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("active_button_text_color")]
        public string ActiveButtonTextColor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("social_media_button_background_color")]
        public string SocialMediaButtonBackgroundColor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("footer_background_color")]
        public string FooterBackgroundColor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("footer_text_color")]
        public string FooterTextColor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = "custom";

        [JsonProperty("ribbon_background_color")]
        public string RibbonBackgroundColor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ribbon_text_color")]
        public string RibbonTextColor { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
