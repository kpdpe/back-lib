
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class BusinessSettings
    {
        public enum Setting
        {
            NA = -1,
            AcceptTip = 0,
            RequireEmail = 1
        }
        public static Setting StringToSetting(string settingString)
        {
            Setting setting = Setting.NA;

            switch (settingString)
            {
                case "accept_tip": setting = Setting.AcceptTip; break;
                case "require_email": setting = Setting.RequireEmail; break;
                default: setting = Setting.NA; break;
            }

            return setting;
        }

        public static string SettingToString(BusinessSettings.Setting setting)
        {
            string settingString = "na";

            switch (setting)
            {
                case Setting.AcceptTip: settingString = "accept_tip"; break;
                case Setting.RequireEmail: settingString = "require_email"; break;
                default: settingString = "na"; break;
            }

            return settingString;
        }
    }
}
