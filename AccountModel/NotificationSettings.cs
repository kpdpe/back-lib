using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Account.Model
{
    public class NotificationSetting
    {
        public NotificationSetting(int id, string group, string description, bool set)
        {
            ID = id;
            Group = group;
            Description = description;
            Set = set;
        }

        [JsonProperty("id")]
        public int ID { get; set; } = 0;

        [JsonProperty("group")]
        public string Group { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("set")]
        public bool Set { get; set; } = false;
    }

    public class Notification
    {
        public static Predicate<NotificationSetting> ByID(int id)
        {
            return delegate (NotificationSetting setting)
            {
                return setting.ID == id;
            };
        }

        public NotificationSetting Find(int id)
        {
            return Settings.Find(ByID(id));
        }

        public bool IsSet(SettingTypes.NotificationSetting settingType)
        {
            bool isSet = false;

            foreach (NotificationSetting setting in Settings)
            {
                if (setting.ID == (int)settingType)
                {
                    isSet = setting.Set;
                    break;
                }
            }

            return isSet;
        }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("settings")]
        public List<NotificationSetting> Settings { get; set; } = new List<NotificationSetting>();
    }

    public class PushNotification : Notification
    {
        public PushNotification()
        {
            Name = NotificationType.TypeToString(NotificationType.Type.PushNotification);
            Settings = new List<NotificationSetting>()
            {
                new NotificationSetting((int) SettingTypes.NotificationSetting.PushOnMoneyReceived, "Payment", "When I received money", true),
                new NotificationSetting((int) SettingTypes.NotificationSetting.PushOnMoneySent, "Payment", "When I sent money", true),
                new NotificationSetting((int) SettingTypes.NotificationSetting.PushOnPayment, "Payment", "When I paid", false)
            };
        }
    }

    public class TextNotification : Notification
    {
        public TextNotification()
        {
            Name = NotificationType.TypeToString(NotificationType.Type.TextNotification);
            Settings = new List<NotificationSetting>()
            {
                new NotificationSetting((int) SettingTypes.NotificationSetting.TextOnMoneyReceived, "Payment", "When I received money", true),
                new NotificationSetting((int) SettingTypes.NotificationSetting.TextOnMoneySent, "Payment", "When I sent money", true),
                new NotificationSetting((int) SettingTypes.NotificationSetting.TextOnPayment, "Payment", "When I paid", false)
            };
        }
    }

    public class EmailNotification : Notification
    {
        public EmailNotification()
        {
            Name = NotificationType.TypeToString(NotificationType.Type.EmailNotification);
            Settings = new List<NotificationSetting>()
            {
#if false
                new NotificationSetting((int) SettingTypes.NotificationSetting.EmailOnMoneyReceived, "Payment", "When I received money", true),
                new NotificationSetting((int) SettingTypes.NotificationSetting.EmailOnMoneySent, "Payment", "When I sent money", true),
                new NotificationSetting((int) SettingTypes.NotificationSetting.EmailOnMoneyRequested, "Payment", "When I requested money", true),
                new NotificationSetting((int) SettingTypes.NotificationSetting.EmailOnDeclinedRequest, "Payment", "When a contact declined my contact", true),
                new NotificationSetting((int) SettingTypes.NotificationSetting.EmailOnPayment, "Payment", "When I paid", false)
#endif
            };
        }

    }

    public class NotificationSettings
    {
        public NotificationSettings()
        {
        }

        public static NotificationSettings Create()
        {
            return new NotificationSettings()
            {
                Notifications = new List<Notification>()
                 {
#if false
                     new PushNotification(),
#endif
                     new TextNotification(),
                     new EmailNotification()
                 }
            };
        }

        public Notification GetEmailNotificationSettings()
        {
            Notification notifyByEmail = null;

            string email = NotificationType.TypeToString(NotificationType.Type.EmailNotification).ToLower().Trim();
            foreach (Notification notification in Notifications)
            {
                if (string.Compare(email, notification.Name, true) == 0)
                {
                    notifyByEmail = notification;
                    break;
                }
            }

            return notifyByEmail;
        }

        public Notification GetTextNotificationSettings()
        {
            Notification notifyByText = null;

            string text = NotificationType.TypeToString(NotificationType.Type.TextNotification).ToLower().Trim();
            foreach (Notification notification in Notifications)
            {
                if (string.Compare(text, notification.Name, true) == 0)
                {
                    notifyByText = notification;
                    break;
                }
            }

            return notifyByText;
        }

        public Notification GetPushNotificationSettings()
        {
            Notification notifyByPush = null;

            string push = NotificationType.TypeToString(NotificationType.Type.PushNotification).ToLower().Trim();
            foreach (Notification notification in Notifications)
            {
                if (string.Compare(push, notification.Name, true) == 0)
                {
                    notifyByPush = notification as PushNotification;
                    break;
                }
            }

            return notifyByPush;
        }

        public bool Notify(int settingID)
        {
            NotificationSetting setting = null;
            foreach (Notification notification in Notifications)
            {
                setting = notification.Find(settingID);
                if (setting != null)
                {
                    break;
                }
            }

            // Didn't find any setting
            if (setting == null)
            {
                throw ResponseStatusFactory.BadRequest(string.Format("No setting with id={0}", settingID));
            }

            return setting.Set;
        }

        [JsonProperty("notifications")]
        public List<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
