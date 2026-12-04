using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("SocialAccount")]
    public class SocialAccountDb
    {
        [PrimaryKey]
        public string SocialAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PlatformType { get; set; } = DefaultValue.EMPTY_STRING;

        public string PlatformUserID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PlatformUserName { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccessToken { get; set; } = DefaultValue.EMPTY_STRING;

        public string RefreshToken { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime? TokenExpirationDate { get; set; }

        public bool IsConnected { get; set; } = false;

        public bool AutoPost { get; set; } = true;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();
    }
}
