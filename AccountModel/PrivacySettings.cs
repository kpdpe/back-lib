using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class PrivacySetting
    {
        public PrivacySetting(int id, string title, string group, string description, bool set)
        {
            ID = id;
            Title = title;
            Group = group;
            Description = description;
            Set = set;
        }

        [JsonProperty("title")]
        public string Title { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("id")]
        public int ID { get; set; } = 0;

        [JsonProperty("group")]
        public string Group { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("set")]
        public bool Set { get; set; } = false;
    }

    public class PrivacySettings
    {
        public PrivacySettings()
        {
        }

        public static PrivacySettings Create()
        {
            return new PrivacySettings()
            {
                Settings = new List<PrivacySetting>()
                {
#if false
                    new PrivacySetting((int) PrivacyLevel.Level.PRIVACY_PUBLIC, "Public", "Privacy", "Everyone can see my transactions", true),
                    new PrivacySetting((int) PrivacyLevel.Level.PRIVACY_FRIENDS, "Friends", "Privacy", "My contacts can see my transactions", false),
                    new PrivacySetting((int) PrivacyLevel.Level.PRIVACY_PRIVATE, "Private", "Privacy", "I can see my transactions", false)
#endif
                }
            };
        }

        public static Predicate<PrivacySetting> ByID(int id)
        {
            return delegate (PrivacySetting setting)
            {
                return setting.ID == id;
            };
        }

        protected PrivacySetting Find(int id)
        {
            return Settings.Find(ByID(id));
        }

        [JsonProperty("settings")]
        public List<PrivacySetting> Settings { get; set; } = new List<PrivacySetting>();

        public PrivacyLevel.Level GetPrivacyLevel()
        {
            PrivacyLevel.Level level = PrivacyLevel.Level.PRIVACY_PRIVATE;

            foreach (PrivacySetting setting in Settings)
            {
                if (setting.Set == true)
                {
                    level = (PrivacyLevel.Level)setting.ID;
                    break;
                }
            }

            return level;
        }
    }
}
