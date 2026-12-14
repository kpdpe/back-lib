using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ScanPay.DataModel.Model
{
    public class OutreachAssets
    {
        [JsonProperty("emails")]
        public List<OutreachEmailAsset> Emails { get; set; } = new();

        [JsonProperty("sms_messages")]
        public List<OutreachSmsAsset> SmsMessages { get; set; } = new();

        [JsonProperty("social_posts")]
        public List<OutreachSocialPostAsset> SocialPosts { get; set; } = new();

        [JsonProperty("tasks")]
        public List<OutreachTaskAsset> Tasks { get; set; } = new();
    }

    public abstract class OutreachAssetBase
    {
        [JsonProperty("asset_id")]
        public string AssetID { get; set; } =
            Guid.NewGuid().ToString();

        [JsonProperty("week_number")]
        public int WeekNumber { get; set; }

        [JsonProperty("status_state")]
        public string StatusState { get; set; } =
            "draft";

        [JsonProperty("approved")]
        public bool Approved { get; set; }

        [JsonProperty("scheduled_date")]
        public DateTime? ScheduledDate { get; set; }

        [JsonProperty("published_date")]
        public DateTime? PublishedDate { get; set; }
    }

    public class OutreachTaskAsset : OutreachAssetBase
    {
        [JsonProperty("task_type")]
        public string TaskType { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("title")]
        public string Title { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("day_number")]
        public int DayNumber { get; set; }
    }

    public class OutreachEmailAsset : OutreachAssetBase
    {
        [JsonProperty("editor_json", NullValueHandling = NullValueHandling.Ignore)]
        public string? EditorJson { get; set; }
        [JsonProperty("editor_revision", DefaultValueHandling = DefaultValueHandling.Ignore)]
        public long EditorRevision { get; set; }
        [JsonProperty("legacy_body", NullValueHandling = NullValueHandling.Ignore)]
        public string? LegacyBody { get; set; }
        [JsonProperty("plain_text", NullValueHandling = NullValueHandling.Ignore)]
        public string? PlainText { get; set; }

        /// <summary>
        /// Canonical JSON contract.
        ///
        /// Supports:
        /// "donor_groups": ["id-1", "id-2"]
        /// "donor_groups": "id-1"
        /// </summary>
        [JsonProperty("donor_groups")]
        [JsonConverter(typeof(StringOrArrayJsonConverter))]
        public List<string> DonorGroups { get; set; } = new();

        /// <summary>
        /// Backward compatibility for older AI responses using
        /// the singular property name "donor_group".
        ///
        /// This property is accepted during deserialization but
        /// is not written during serialization.
        /// </summary>
        [JsonProperty("donor_group")]
        private JToken? LegacyDonorGroup
        {
            set
            {
                MergeDonorGroups(
                    StringOrArrayJsonConverter.ReadValues(value));
            }
        }

        [JsonIgnore]
        public string DonorGroup
        {
            get => DonorGroups.FirstOrDefault()
                   ?? DefaultValue.EMPTY_STRING;

            set
            {
                DonorGroups = string.IsNullOrWhiteSpace(value)
                    ? new List<string>()
                    : new List<string>
                    {
                        value.Trim()
                    };
            }
        }

        [JsonProperty("subject")]
        public string Subject { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("body")]
        public string Body { get; set; } =
            DefaultValue.EMPTY_STRING;

        private void MergeDonorGroups(
            IEnumerable<string>? values)
        {
            if (values == null)
            {
                return;
            }

            DonorGroups ??= new List<string>();

            DonorGroups = DonorGroups
                .Concat(values)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }

    public class OutreachSmsAsset : OutreachAssetBase
    {
        [JsonProperty("body")]
        public string Body { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("donor_groups")]
        [JsonConverter(typeof(StringOrArrayJsonConverter))]
        public List<string> DonorGroups { get; set; } = new();

        [JsonProperty("day_number")]
        public int DayNumber { get; set; } = 1;

        [JsonProperty("batch_id")]
        public string BatchID { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class OutreachSocialPostAsset : OutreachAssetBase
    {
        [JsonProperty("day_number")]
        public int DayNumber { get; set; } = 1;

        [JsonProperty("connection_id")]
        public string ConnectionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("page_id")]
        public string PageID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("social_post_id")]
        public string SocialPostID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("platform")]
        public string Platform { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("content")]
        public string Content { get; set; } =
            DefaultValue.EMPTY_STRING;
    }

    /// <summary>
    /// Accepts either:
    ///
    /// "value"
    ///
    /// or:
    ///
    /// ["value-1", "value-2"]
    /// </summary>
    public sealed class StringOrArrayJsonConverter
        : JsonConverter<List<string>>
    {
        public override List<string> ReadJson(
            JsonReader reader,
            Type objectType,
            List<string>? existingValue,
            bool hasExistingValue,
            JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return new List<string>();
            }

            var token = JToken.Load(reader);

            return ReadValues(token);
        }

        public override void WriteJson(
            JsonWriter writer,
            List<string>? value,
            JsonSerializer serializer)
        {
            var normalized = Normalize(value);

            serializer.Serialize(
                writer,
                normalized);
        }

        public static List<string> ReadValues(
            JToken? token)
        {
            if (token == null ||
                token.Type == JTokenType.Null ||
                token.Type == JTokenType.Undefined)
            {
                return new List<string>();
            }

            if (token.Type == JTokenType.String)
            {
                return Normalize(
                    new[]
                    {
                        token.Value<string>()
                    });
            }

            if (token.Type == JTokenType.Array)
            {
                return Normalize(
                    token
                        .Children()
                        .Where(x =>
                            x.Type == JTokenType.String)
                        .Select(x =>
                            x.Value<string>()));
            }

            throw new JsonSerializationException(
                $"Expected a string or array of strings, " +
                $"but received '{token.Type}'.");
        }

        private static List<string> Normalize(
            IEnumerable<string?>? values)
        {
            return values?
                .Where(x =>
                    !string.IsNullOrWhiteSpace(x))
                .Select(x =>
                    x!.Trim())
                .Distinct(
                    StringComparer.OrdinalIgnoreCase)
                .ToList()
                ?? new List<string>();
        }
    }
}