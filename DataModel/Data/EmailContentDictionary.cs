using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ScanPay.DataModel.Model
{
    public sealed class EmailPersonalizeField
    {
        [JsonProperty("label")] public string Label { get; set; } = "";
        [JsonProperty("input_type")] public string InputType { get; set; } = "text";
        [JsonProperty("target")] public string Target { get; set; } = "facts";
        [JsonProperty("help_text")] public string HelpText { get; set; } = "";
        [JsonProperty("required")] public bool Required { get; set; }
        [JsonProperty("max_length")] public int MaxLength { get; set; } = 1500;
        [JsonProperty("order")] public int Order { get; set; }
        [JsonProperty("advanced")] public bool Advanced { get; set; }
        [JsonProperty("default_value")] public string DefaultValue { get; set; } = "";
        [JsonProperty("options")] public List<string> Options { get; set; } = new();
        [JsonProperty("goals")] public List<string> Goals { get; set; } = new();
        [JsonProperty("goal_labels")] public Dictionary<string, string> GoalLabels { get; set; } = new();
    }

    /// <summary>Authoring metadata shared by the token glossary and AI proposal validation.</summary>
    public static class EmailContentDictionary
    {
        public const int MaximumPayloadLength = 16000;
        private static readonly string[] Goals = { "donate", "event", "update", "thanks", "welcome", "other" };

        public static List<TokenGlossaryItem> Merge(IEnumerable<TokenGlossaryItem> configured)
        {
            using var stream = typeof(EmailContentDictionary).Assembly.GetManifestResourceStream("EmailPersonalizeDefaults.json")
                ?? throw new InvalidOperationException("Email dictionary defaults are missing.");
            using var reader = new System.IO.StreamReader(stream);
            var defaults = JsonConvert.DeserializeObject<List<TokenGlossaryItem>>(reader.ReadToEnd())!;
            var entries = defaults.ToDictionary(item => item.Token, StringComparer.Ordinal);
            foreach (var item in configured)
            {
                // Older glossary entries can update definitions without erasing form metadata.
                if (entries.TryGetValue(item.Token, out var existing) && item.Personalize == null)
                    item.Personalize = existing.Personalize;
                entries[item.Token] = item;
            }
            foreach (var item in entries.Values.Where(item => item.Personalize != null)) ValidateDefinition(item);
            if (entries.Values.Count(item => item.Personalize != null) > 50)
                throw new ArgumentException("At most 50 authoring fields are supported.");
            return entries.Values.ToList();
        }

        public static void ValidateDefinition(TokenGlossaryItem item)
        {
            var field = item.Personalize!;
            // Authoring tokens cannot shadow recipient, transaction, system or URL tokens.
            if (!Regex.IsMatch(item.Token, @"^\[CONTENT_[A-Z0-9_]{1,64}\]$") ||
                string.IsNullOrWhiteSpace(field.Label) || field.Label.Length > 120 || field.HelpText.Length > 500 ||
                !new[] { "text", "multiline", "select" }.Contains(field.InputType) ||
                !new[] { "facts", "instruction", "tone" }.Contains(field.Target) ||
                field.MaxLength < 1 || field.MaxLength > 3000 || field.DefaultValue.Length > field.MaxLength ||
                field.Goals.Any(goal => !Goals.Contains(goal)) || field.GoalLabels.Any(pair => !Goals.Contains(pair.Key) || pair.Value.Length > 120) ||
                (field.InputType == "select" && (field.Options.Count == 0 || field.Options.Count > 30 ||
                    field.Options.Any(value => string.IsNullOrWhiteSpace(value) || value.Length > field.MaxLength) ||
                    (field.DefaultValue.Length > 0 && !field.Options.Contains(field.DefaultValue)))) ||
                (field.Target == "tone" && field.MaxLength > 500))
                throw new ArgumentException("Invalid email authoring metadata for " + item.Token);
        }

        public static JObject ValidateValues(string json, IEnumerable<TokenGlossaryItem> dictionary, string goal, bool requireValues)
        {
            if (!Goals.Contains(goal)) throw new ArgumentException("Choose an email goal before personalizing.");
            if (json.Length > MaximumPayloadLength) throw new ArgumentException("Email personalization is too large.");
            var values = JObject.Parse(json, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
            var available = dictionary.Where(item => item.Personalize != null &&
                (item.Personalize.Goals.Count == 0 || item.Personalize.Goals.Contains(goal))).ToDictionary(item => item.Token);
            if (values.Properties().Any(property => !available.ContainsKey(property.Name)))
                throw new ArgumentException("An email content field is no longer available. Reload the assistant.");
            var result = new JObject();
            foreach (var item in available.Values)
            {
                ValidateDefinition(item);
                var field = item.Personalize!;
                var value = values[item.Token];
                if (value != null && value.Type != JTokenType.String) throw new ArgumentException("Content values must be text.");
                var text = value?.Value<string>()?.Trim() ?? field.DefaultValue;
                if (requireValues && field.Required && string.IsNullOrWhiteSpace(text)) throw new ArgumentException(field.Label + " is required.");
                if (text.Length > field.MaxLength || (text.Length > 0 && field.InputType == "select" && !field.Options.Contains(text)))
                    throw new ArgumentException("Invalid value for " + field.Label + ".");
                if (text.Length > 0) result[item.Token] = new JObject {
                    ["label"] = field.GoalLabels.TryGetValue(goal, out var label) ? label : field.Label,
                    ["target"] = field.Target, ["value"] = text
                };
            }
            return result;
        }
    }
}
