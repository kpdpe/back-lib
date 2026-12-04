using Newtonsoft.Json;
using ScanPay.Account.Model;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System.Collections;

namespace ScanPay.Organization.Model
{
    public class OrganizationSettings
    {
        [JsonProperty("accept_payment_settings")]
        public AcceptPaymentSettings AcceptPaymentSettings { get; set; } = new AcceptPaymentSettings();

        [JsonProperty("fee_settings")]
        public FeeSettings FeeSettings { get; set; } = new FeeSettings(AccountType.TypeToString(AccountType.Type.Organization)) { };

        [JsonProperty("web_hook_setting")]
        public WebhookSetting WebhookSetting { get; set; } = new WebhookSetting();

        [JsonProperty("trigger_email_settings")]
        public TriggerEmailSettings TriggerEmailSettings { get; set; } = new TriggerEmailSettings();

        [JsonProperty("trigger_sms_settings")]
        public System.Collections.Generic.Dictionary<string, SmsTriggerRule> TriggerSmsSettings { get; set; }
            = new System.Collections.Generic.Dictionary<string, SmsTriggerRule>();

        [JsonProperty("trigger_threshold_settings")]
        public TriggerThresholdSettings TriggerThresholdSettings { get; set; } = new TriggerThresholdSettings();

        [JsonProperty("business_settings")]
        public Hashtable BusinessSettingsTable { get; set; } = new Hashtable() {
            { BusinessSettings.SettingToString(BusinessSettings.Setting.AcceptTip), false },
            { BusinessSettings.SettingToString(BusinessSettings.Setting.RequireEmail), true }
        };

        public bool AcceptTip()
        {
            bool accept = false;

            object obj = BusinessSettingsTable[BusinessSettings.SettingToString(BusinessSettings.Setting.AcceptTip)];
            if (FormatValue.NotNull(obj))
            {
                accept = (bool)obj;
            }

            return accept;
        }

        public bool RequireEmail()
        {
            bool requireEmail = false;

            object obj = BusinessSettingsTable[BusinessSettings.SettingToString(BusinessSettings.Setting.RequireEmail)];
            if (FormatValue.NotNull(obj))
            {
                requireEmail = (bool)obj;
            }

            return requireEmail;
        }
    }
}
