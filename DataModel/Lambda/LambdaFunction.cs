using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class LambdaFunction
    {
        public const string CreateCampaign = "scanpay_create_campaign_qrcode";
        public const string UpdateCampaign = "scanpay_update_campaign_qrcode";
        public const string GetCampaign = "scanpay_get_campaign_qrcode";
        public const string GetCampaigns = "scanpay_get_campaign_qrcodes";
        public const string DeleteCampaign = "scanpay_remove_campaign_qrcode";
        public const string GenerateQRCode = "scanpay_generate_qrcode";
        public const string GetIntakeSettings = "scanpay_get_intake_settings";
        public const string UpdateIntakeSettings = "scanpay_update_intake_settings";
    }
}
