using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("OutreachAsset")]
    public sealed class OutreachAssetDb
    {
        /*
         * Canonical identifier shared throughout the
         * outreach scheduling pipeline.
         */
        [PrimaryKey]
        public string OutreachAssetID
        {
            get;
            set;
        } = string.Empty;

        [Index]
        public string AccountID
        {
            get;
            set;
        } = string.Empty;

        [Index]
        public string ConversationID
        {
            get;
            set;
        } = string.Empty;

        [Index]
        public string JourneyInstanceID
        {
            get;
            set;
        } = string.Empty;

        /*
         * crm_email
         * social_post
         */
        [Index]
        public string AssetType
        {
            get;
            set;
        } = string.Empty;

        /*
         * Friendly asset name, such as:
         * Launch Email
         * Final Reminder
         */
        public string AssetName
        {
            get;
            set;
        } = string.Empty;

        /*
         * Email subject.
         *
         * For non-email assets this can remain empty.
         */
        public string Subject
        {
            get;
            set;
        } = string.Empty;

        /*
         * Generic body/content value.
         *
         * This is useful when callers do not need to distinguish
         * between HTML and plain-text email content.
         */
        public string Body
        {
            get;
            set;
        } = string.Empty;

        /*
         * HTML email content.
         */
        public string HtmlContent
        {
            get;
            set;
        } = string.Empty;

        /*
         * Plain-text email content.
         */
        public string TextContent
        {
            get;
            set;
        } = string.Empty;

        /*
         * Social post platform.
         *
         * Examples:
         * facebook
         * instagram
         * linkedin
         */
        public string Platform
        {
            get;
            set;
        } = string.Empty;

        /*
         * Social post caption or content.
         */
        public string Content
        {
            get;
            set;
        } = string.Empty;

        /*
         * Optional image used by the asset.
         */
        public string ImageUrl
        {
            get;
            set;
        } = string.Empty;

        /*
         * Optional destination or CTA URL.
         */
        public string LinkUrl
        {
            get;
            set;
        } = string.Empty;

        public string Description
        {
            get;
            set;
        } = string.Empty;

        /*
         * draft
         * approved
         * scheduled
         * processing
         * published
         * failed
         * cancelled
         */
        [Index]
        public string StatusState
        {
            get;
            set;
        } = string.Empty;

        public int Sequence
        {
            get;
            set;
        }

        public int WeekNumber
        {
            get;
            set;
        }

        public int DayNumber
        {
            get;
            set;
        }

        /*
         * Complete serialized asset payload.
         *
         * Keep this for fields that are specific to an asset type,
         * but do not rely on it as the only place containing the
         * subject and body.
         */
        public string ContentJson
        {
            get;
            set;
        } = string.Empty;

        public DateTime CreateDate
        {
            get;
            set;
        }

        public DateTime LastUpdate
        {
            get;
            set;
        }
    }
}
