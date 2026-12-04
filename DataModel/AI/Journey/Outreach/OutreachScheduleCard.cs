using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class OutreachScheduleCard
    {
        [JsonProperty("schedule_items")]
        public List<OutreachScheduleItem> ScheduleItems { get; set; } = new();

        [JsonProperty("actions")]
        public List<JourneyAction> Actions { get; set; } = new();
    }

    public class OutreachScheduleItem
    {
        [JsonProperty("asset_id")]
        public string AssetID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("asset_type")]
        public string AssetType { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("asset_name")]
        public string AssetName { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("task_type")]
        public string TaskType { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("title")]
        public string Title { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("scheduled_date")]
        public string ScheduledDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } =
            StatusStateType.StatusToString(
                StatusStateType.Type.Scheduled);
    }

    public class OutreachScheduleSendEmailItem
        : OutreachScheduleItem
    {
        [JsonProperty("week_number")]
        public int WeekNumber { get; set; }

        [JsonProperty("day_number")]
        public int DayNumber { get; set; }

        [JsonProperty("subject")]
        public string Subject { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("preview_text")]
        public string PreviewText { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("html_content")]
        public string HtmlContent { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("text_content")]
        public string TextContent { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("call_to_action")]
        public string CallToAction { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("button_text")]
        public string ButtonText { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("button_url")]
        public string ButtonUrl { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("image_urls")]
        public List<string> ImageUrls { get; set; } =
            [];

        [JsonProperty("crm_donor_groups")]
        public List<CRMDonorGroup> DonorGroups { get; set; } =
            [];
    }

    public class OutreachScheduleCreateSocialPostItem
        : OutreachScheduleItem
    {
        [JsonProperty("week_number")]
        public int WeekNumber { get; set; }

        [JsonProperty("day_number")]
        public int DayNumber { get; set; }

        // Platform type (facebook, instagram, linkedin, etc.)
        [JsonProperty("platform")]
        public string Platform { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("content")]
        public string Content { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("image_urls")]
        public List<string> ImageUrls { get; set; } =
            [];

        [JsonProperty("call_to_action")]
        public string CallToAction { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("button_url")]
        public string ButtonUrl { get; set; } =
            DefaultValue.EMPTY_STRING;
    }

    public class OutreachScheduleTaskItem : OutreachScheduleItem
    {
    }
}