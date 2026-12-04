using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SocialAccount
    {
        [JsonProperty("social_account_id")]
        public string SocialAccountID { get; set; } = "";

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = "";

        [JsonProperty("platform_type")]
        public string PlatformType { get; set; } = "";

        [JsonProperty("platform_user_id")]
        public string PlatformUserID { get; set; } = "";

        [JsonProperty("platform_user_name")]
        public string PlatformUserName { get; set; } = "";

        [JsonProperty("access_token")]
        public string AccessToken { get; set; } = "";

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; } = "";

        [JsonProperty("token_expiration_date")]
        public DateTime? TokenExpirationDate { get; set; }

        [JsonProperty("is_connected")]
        public bool IsConnected { get; set; }

        [JsonProperty("auto_post")]
        public bool AutoPost { get; set; }

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; }

        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; }
    }
}
