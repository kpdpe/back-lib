using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ServiceIconUrl
    {
        public const string RAFFLE_ICON_URL = "https://gany-content-145505076425.s3.us-east-1.amazonaws.com/00000000-0000-0000-0000-000000000000/image/raffle/default_raffle_icon.png";
        public const string AUCTION_ICON_URL = "https://gany-content-145505076425.s3.us-east-1.amazonaws.com/00000000-0000-0000-0000-000000000000/image/auction/default_auction_icon.png";
        public const string STORE_ICON_URL = "https://gany-content-145505076425.s3.us-east-1.amazonaws.com/00000000-0000-0000-0000-000000000000/image/shop/default_store_icon.png";
        public const string TICKET_ICON_URL = "https://gany-content-145505076425.s3.us-east-1.amazonaws.com/00000000-0000-0000-0000-000000000000/image/event/default_event_icon.png";
        public const string DONATION_ICON_URL = "https://gany-content-145505076425.s3.us-east-1.amazonaws.com/00000000-0000-0000-0000-000000000000/image/donate/default_donate_icon.png";
        public const string CLASS_ICON_URL = "https://gany-content-145505076425.s3.us-east-1.amazonaws.com/00000000-0000-0000-0000-000000000000/image/class/default_class_icon.png";
        public const string COMMUNITY_ICON_URL = "https://gany-content-145505076425.s3.us-east-1.amazonaws.com/00000000-0000-0000-0000-000000000000/image/community/default_community_icon.png";
    }

    public class ServiceInfo
    {
        [JsonProperty("available")]
        public bool Available { get; set; } = false;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("banner_title")]
        public string  BannerTitle { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("banner_icon")]
        public string BannerIconUrl { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
