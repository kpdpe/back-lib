using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class Settings
    {
        public Settings()
        {
        }

        public static Settings Create()
        {
            Settings mySettings =  new Settings()
            {
                Payment = PaymentSettings.Create(),
                Security = SecuritySettings.Create(),
                Notification = NotificationSettings.Create(),
                AcceptPayment = AcceptPaymentSettings.Create()
            };

            return mySettings;
        }

        [JsonProperty("payment_settings")]
        public PaymentSettings Payment { get; set; } = new PaymentSettings();

        [JsonProperty("security_settings")]
        public SecuritySettings Security { get; set; } = new SecuritySettings();

        [JsonProperty("notification_settings")]
        public NotificationSettings Notification { get; set; } = new NotificationSettings();

        [JsonProperty("accept_payment_settings")]
        public AcceptPaymentSettings AcceptPayment { get; set; } = new AcceptPaymentSettings();
    }
}
