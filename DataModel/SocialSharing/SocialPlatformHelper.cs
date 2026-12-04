using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class SocialPlatformHelper
    {
        private static readonly HashSet<string> ValidPlatforms =
            new(StringComparer.OrdinalIgnoreCase)
            {
            SocialPlatformTypes.Facebook,
            SocialPlatformTypes.Instagram,
            SocialPlatformTypes.LinkedIn,
            SocialPlatformTypes.X,
            SocialPlatformTypes.Threads,
            SocialPlatformTypes.TikTok,
            SocialPlatformTypes.YouTube,
            SocialPlatformTypes.Nextdoor,
            SocialPlatformTypes.Reddit,
            SocialPlatformTypes.Discord,
            SocialPlatformTypes.WhatsApp,
            SocialPlatformTypes.Telegram,
            SocialPlatformTypes.Email,
            SocialPlatformTypes.SMS,
            SocialPlatformTypes.GoogleBusiness
            };

        public static bool IsValid(string platform)
        {
            return !string.IsNullOrWhiteSpace(platform) &&
                   ValidPlatforms.Contains(platform);
        }
    }
}
