using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.ScheduleTask.Model
{
    public static class ScheduleTaskTypes
    {
        public const string SendEmail =
            "send_email";

        public const string SendSms =
            "send_sms";

        public const string CreateSocialPost =
            "create_social_post";

        public const string PublishSocialPost =
            "publish_social_post";

        public const string CampaignProgressCheck =
            "campaign_progress_check";

        public const string GenerateReport =
            "generate_report";

        public const string ExecuteJourneyAction =
            "execute_journey_action";

        public const string ExecuteWorkflowStep =
            "execute_workflow_step";
    }
}
