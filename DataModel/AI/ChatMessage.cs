using Newtonsoft.Json;
using ScanPay.AI.Model;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public sealed class ChatMessage
    {
        public ChatMessage()
        {
        }

        public ChatMessage(
            string role,
            string content)
        {
            Role = role;
            Content = content;
        }

        [JsonProperty("role")]
        public string Role
        {
            get;
            set;
        } = "";

        [JsonProperty("content")]
        public string Content
        {
            get;
            set;
        } = "";

        /*
         * Structured UI blocks associated with this message.
         *
         * This allows journey cards such as:
         *
         *   campaign_recommendation
         *   campaign_draft_review
         *   campaign_published
         *   outreach_recommendation
         *   outreach_draft_review
         *
         * to be persisted and replayed without serializing
         * them into Content.
         *
         * Existing conversations containing only Role/Content
         * remain fully backward compatible.
         */
        [JsonProperty("blocks")]
        public List<ChatBlock> Blocks
        {
            get;
            set;
        } = new List<ChatBlock>();
    }

    public sealed class ConversationState
    {
        [JsonProperty("summary")]
        public string Summary
        {
            get;
            set;
        } = "";

        [JsonProperty("recent_messages")]
        public List<ChatMessage> RecentMessages
        {
            get;
            set;
        } = new List<ChatMessage>();

        [JsonProperty("user_id")]
        public string UserID
        {
            get;
            set;
        } = "";

    }
}