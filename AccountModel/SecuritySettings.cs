using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class SecuritySetting
    {
        public SecuritySetting(int id, string title, string group, string description, bool set)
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

    public class SecuritySettings
    {
        public SecuritySettings()
        {
        }

        public static SecuritySettings Create()
        {
            return new SecuritySettings()
            {
                Settings = new List<SecuritySetting>()
                {
#if false
                    new SecuritySetting((int)SettingTypes.SecuritySetting.SendFundRequirePin, "Send Fund", "Transfer", "Require pin for sending fund", true),
                    new SecuritySetting((int)SettingTypes.SecuritySetting.TransferFundRequirePin, "Trasnfer Fund", "Transfer", "Require pin for transfering fund", true)
                    new SecuritySetting((int)SettingTypes.SecuritySetting.NewDeviceConfirmation, "New Deivce", "Hardware", "Require New Device Confirmation", true),
                    new SecuritySetting((int)SettingTypes.SecuritySetting.ForcePasswordChange, "Change Password", "Identity", "Require Password Change Every 3 Months", false),
                    new SecuritySetting((int)SettingTypes.SecuritySetting.WithdrawFundRequirePin, "Withdraw Fund", "Transfer", "Require pin for withdrawing fund", true),
#else
                    new SecuritySetting((int)SettingTypes.SecuritySetting.EnableSMS2FA, "SMS MFA", "2FA", "Require MFA via SMA", false),
                    new SecuritySetting((int)SettingTypes.SecuritySetting.EnableTOTP2FA, "TOTP MFA", "2FA", "Require MFA via TOTP", false),

#endif
                }
            };
        }

        public static Predicate<SecuritySetting> ByID(int id)
        {
            return delegate (SecuritySetting setting)
            {
                return setting.ID == id;
            };
        }

        protected SecuritySetting Find(int id)
        {
            return Settings.Find(ByID(id));
        }

        public bool PinForSending()
        {
            return Find((int)SettingTypes.SecuritySetting.SendFundRequirePin).Set;
        }

        public bool PinForWithdrawing()
        {
            return Find((int)SettingTypes.SecuritySetting.WithdrawFundRequirePin).Set;
        }

        public bool NewDeviceConfirmation()
        {
            return Find((int)SettingTypes.SecuritySetting.NewDeviceConfirmation).Set;
        }

        public bool ChangePassword()
        {
            return Find((int)SettingTypes.SecuritySetting.ForcePasswordChange).Set;
        }

        public bool SMS2FA()
        {
            return Find((int)SettingTypes.SecuritySetting.EnableSMS2FA).Set;
        }

        public bool TOTP2FA()
        {
            return Find((int)SettingTypes.SecuritySetting.EnableTOTP2FA).Set;
        }

        [JsonProperty("settings")]
        public List<SecuritySetting> Settings { get; set; } = new List<SecuritySetting>();
    }
}
