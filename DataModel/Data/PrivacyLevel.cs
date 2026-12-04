using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class PrivacyLevel
    {
        public enum Level { PRIVACY_PRIVATE = 1, PRIVACY_FRIENDS = 2, PRIVACY_PUBLIC = 3 };

        public Level StringToLevel(string level)
        {
            Level privacyLevel = Level.PRIVACY_PRIVATE;

            string lowerCase = FormatValue.Replace(level.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "public": privacyLevel = Level.PRIVACY_PUBLIC; break;
                case "friends": privacyLevel = Level.PRIVACY_FRIENDS; break;
                case "private": privacyLevel = Level.PRIVACY_PRIVATE; break;
                default: privacyLevel = Level.PRIVACY_PRIVATE; break;
            }

            return privacyLevel;
        }

        public static string LevelToString(Level level)
        {
            string levelString = "private";

            switch (level)
            {
                case Level.PRIVACY_PUBLIC: levelString = "public"; break;
                case Level.PRIVACY_FRIENDS: levelString = "friends"; break;
                case Level.PRIVACY_PRIVATE: levelString = "private"; break;
                default: levelString = "private"; break;
            }

            return levelString;
        }

        public static string LevelToFriendlyString(Level level)
        {
            string levelString = "Private";

            switch (level)
            {
                case Level.PRIVACY_PUBLIC: levelString = "Public"; break;
                case Level.PRIVACY_FRIENDS: levelString = "Friends"; break;
                case Level.PRIVACY_PRIVATE: levelString = "Private"; break;
                default: levelString = "Private"; break;
            }

            return levelString;
        }
    }
}
