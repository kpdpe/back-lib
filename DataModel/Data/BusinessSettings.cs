using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public sealed class BusinessSettings
    {
        public enum Setting
        {
            NA=-1,
            AcceptTip=0,
            CashOnly=1
        }
      
        public static Setting StringToSetting(string settingString)
        {
            Setting setting = Setting.NA;
            string lowerCase = FormatValue.Replace(settingString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "accept_tip": setting = Setting.AcceptTip; break;
                case "cash_only": setting = Setting.CashOnly; break;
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
                case Setting.CashOnly: settingString = "cash_only"; break;
                default: settingString = "na"; break;
            }

            return settingString;
        }

        public static string SettingToFriendlyString(BusinessSettings.Setting setting)
        {
            string settingString = "NA";

            switch (setting)
            {
                case Setting.AcceptTip: settingString = "Accept Tip"; break;
                case Setting.CashOnly: settingString = "Cash Only"; break;
                default: settingString = "NA"; break;
            }

            return settingString;
        }
    }
}
