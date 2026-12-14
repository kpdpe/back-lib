using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class OutreachAssetsCard
    {
        [JsonProperty("emails")]
        public List<OutreachEmailAsset> Emails { get; set; } = new();

        [JsonProperty("sms_messages")]
        public List<OutreachSmsAsset> SmsMessages { get; set; } = new();

        [JsonProperty("social_posts")]
        public List<OutreachSocialPostAsset> SocialPosts { get; set; } = new();

        [JsonProperty("tasks")]
        public List<OutreachTaskAsset> Tasks { get; set; } = new();

        [JsonProperty("actions")]
        public List<JourneyAction> Actions { get; set; } = new();


        private static List<JourneyAction> BuildAssetsActions(
            OutreachAssets assets)
        {
            return new List<JourneyAction>
            {
                new JourneyAction
                {
                    ActionType = JourneyActionType.EditOutreachAssets,
                    Label = "Edit Assets",
                    Style = "secondary",
                    RequiresConfirmation = false
                },

                new JourneyAction
                {
                    ActionType = JourneyActionType.PublishOutreach,
                    Label = "Publish Outreach Plan",
                    Description = "Approve this outreach plan and prepare it for scheduling.",
                    Style = "primary",
                    RequiresConfirmation = true
                }
            };
        }
    }
}
