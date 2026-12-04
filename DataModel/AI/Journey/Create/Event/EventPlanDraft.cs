using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace ScanPay.DataModel.Model
{
    public class EventPlanDraft
    {
        [JsonProperty("name")]
        public string EventName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_name")]
        private string LegacyEventName { set { if (string.IsNullOrWhiteSpace(EventName)) EventName = value; } }

        [JsonProperty("event_type")]
        public string EventType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("theme")]
        public string Theme { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_date")]
        public string EventDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_location")]
        public string EventLocation { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("attendance_goal")]
        public int AttendanceGoal { get; set; }

        [JsonProperty("goal_amount")]
        public decimal GoalAmount { get; set; }

        [JsonProperty("ticket_price")]
        public decimal? TicketPrice { get; set; }

        [JsonProperty("ticket_types")]
        public List<TicketType> TicketTypes { get; set; } = new();

        [JsonProperty("sponsor_tiers")]
        public List<EventSponsorTier>? SponsorTiers { get; set; }
            = new();

        [JsonProperty("timeline")]
        public List<EventTimelineItem>? Timeline { get; set; }
            = new();

        [JsonProperty("promotion_plan")]
        public List<EventPromotionItem>? PromotionPlan { get; set; }
            = new();

        [JsonProperty("run_of_show")]
        public List<EventRunOfShowItem>? RunOfShow { get; set; }
            = new();

        [JsonProperty("add_ons")]
        public List<Dictionary<string, object?>> AddOns { get; set; } = new();

        [JsonProperty("donation_tiers")]
        public List<Dictionary<string, object?>> DonationTiers { get; set; } = new();

        [JsonProperty("volunteer_roles")]
        public List<Dictionary<string, object?>> VolunteerRoles { get; set; } = new();

        [JsonProperty("recommended_structure")]
        public Dictionary<string, object?>? RecommendedStructure { get; set; }

        // Newtonsoft leaves nested object-valued properties as JTokens. PocoDynamo
        // must receive ordinary maps/lists/scalars, including inside these maps.
        public void PrepareForPersistence()
        {
            foreach (var item in (AddOns ?? new()).Concat(DonationTiers ?? new()).Concat(VolunteerRoles ?? new()))
                NormalizeMap(item);

            if (RecommendedStructure != null)
                NormalizeMap(RecommendedStructure);
        }

        private static void NormalizeMap(Dictionary<string, object?> map)
        {
            foreach (var key in map.Keys.ToList())
                map[key] = NormalizeValue(map[key]);
        }

        private static object? NormalizeValue(object? value)
        {
            if (value is JValue scalar)
                return scalar.Value;
            if (value is JObject jsonObject)
                return jsonObject.Properties().ToDictionary(p => p.Name, p => NormalizeValue(p.Value));
            if (value is Dictionary<string, object?> map)
            {
                NormalizeMap(map);
                return map;
            }
            if (value is System.Collections.IEnumerable list && value is not string)
                return list.Cast<object?>().Select(NormalizeValue).ToList();

            return value;
        }

        [JsonProperty("supported_capabilities")]
        public Dictionary<string, bool> SupportedCapabilities { get; set; }
            = new(StringComparer.OrdinalIgnoreCase);
    }
}
