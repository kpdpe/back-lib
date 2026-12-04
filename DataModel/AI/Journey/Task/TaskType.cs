using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class TaskType
    {
        public const string NA =
          "na";

        public const string SendCampaignEmail =
            "send_campaign_email";

        public const string SendSMS =
            "send_sms";

        public const string CreateFacebookPost =
            "create_facebook_post";

        public const string CreateInstagramPost =
            "create_instagram_post";

        public const string SendDonorThankYou =
            "send_donor_thank_you";

        public const string UpdateCampaignProgress =
            "update_campaign_progress";

        public const string AIOutreach =
            "ai_outreach";

        public const string FollowUpTask =
            "follow_up_task";
    }
}
