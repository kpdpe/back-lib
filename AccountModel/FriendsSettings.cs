using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class FriendsSetting
    {
        public FriendsSetting(int id, string title, string group, string description, bool set)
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

    public class FriendsSettings
    {

        public FriendsSettings()
        {
        }

        public static FriendsSettings Create()
        {
            return new FriendsSettings()
            {
                Settings = new List<FriendsSetting>()
                {
#if false
                    new FriendsSetting(FriendsSettings.CONTACT, "Contact", "Friends", "Add friends from contact", false),
                    new FriendsSetting((int)SettingTypes.FriendsSetting.Facebook, "Facebook", "Friends", "Add friends from Facebook", false)
#endif
                }
            };
        }

        public static Predicate<FriendsSetting> ByID(int id)
        {
            return delegate (FriendsSetting setting)
            {
                return setting.ID == id;
            };
        }

        protected FriendsSetting Find(int id)
        {
            return Settings.Find(ByID(id));
        }

        [JsonProperty("settings")]
        public List<FriendsSetting> Settings { get; set; } = new List<FriendsSetting>();
    }
}
