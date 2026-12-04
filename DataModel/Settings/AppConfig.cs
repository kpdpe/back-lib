using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class AppConfig
    {
        public const string PLATFORM_SETTINGS = "platform_settings";
        public const string PROCESSOR_SETTINGS = "processor_settings";
        public const string CHARGE_CARD_LOOKUPS = "charge_card_lookups";
        public const string CRYPTO_EXCHANGE_LOOKUPS = "crypto_exchange_rate_lookups";
        public const string CRYPTO_FEE_LOOKUPS = "crypto_fee_lookups";
        public const string CLOUD_SERVICES = "cloud_services";
        public const string TRANSMITTER_SETTINGS = "transmitter_settings";
        public const string LOCATION_SERVICE_KEY = "google_location_service_key";
        public const string SOCIAL_LOGINS = "social_login_credentials";
        public const string DEVOPS = "devops_credentials";
        public const string APPLICATION_SETTINGS = "application_settings";
    }
}
