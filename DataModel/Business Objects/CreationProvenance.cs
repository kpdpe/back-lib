using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using System;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    // This is creation metadata, not a mutable preference or the current editing mode.
    public sealed record CreationProvenance(string? Source, string? RecommendationID,
        string? JourneyID, string? CreatedByUserID)
    {
        public static string JourneyEntrySource(string? source) => source switch
        {
            null or "" or "ai_assistant_journey" => "ai_assistant_journey",
            "ai_guided" => "ai_guided",
            _ => throw new ArgumentException("Unsupported journey entry source.")
        };

        private static string Channel(string channel) => channel.ToLowerInvariant() switch
        {
            "workshop" => "class",
            "ticket" => "event",
            var value => value
        };

        public static async Task<CreationProvenance> ResolveAsync(string owner, string channel,
            string? source, string? recommendationID, string? journeyID, string? actor,
            ILambdaContext context)
        {
            // Do not invent provenance for legacy callers or existing untracked journeys.
            if (string.IsNullOrWhiteSpace(source)) return new(null, null, null, null);
            var recommendation = string.IsNullOrWhiteSpace(recommendationID) ? null
                : await DbCRUD<AIRecommendationDb>.ReadAsync(recommendationID, context);
            var journey = string.IsNullOrWhiteSpace(journeyID) ? null
                : await DbCRUD<AIJourneyStateDb>.ReadAsync(journeyID, context);
            return Validate(owner, channel, source, recommendationID, journeyID, actor, recommendation, journey);
        }

        // Pure validation also supports regression tests without accessing production data.
        public static CreationProvenance Validate(string owner, string channel, string? source,
            string? recommendationID, string? journeyID, string? actor,
            AIRecommendationDb? recommendation, AIJourneyStateDb? journey)
        {
            if (string.IsNullOrWhiteSpace(source)) return new(null, null, null, null);
            if (source == "expert")
            {
                if (!string.IsNullOrWhiteSpace(recommendationID) || !string.IsNullOrWhiteSpace(journeyID))
                    throw new ArgumentException("Expert creation cannot reference an AI recommendation or journey.");
                return new(source, null, null, actor);
            }
            if (source is not ("ai_guided" or "ai_assistant_journey"))
                throw new ArgumentException("Unsupported channel creation source.");
            if (recommendation == null || recommendation.RecommendationID != recommendationID ||
                recommendation.AccountID != owner || Channel(recommendation.Channel) != Channel(channel) ||
                string.IsNullOrWhiteSpace(recommendation.ResultJson))
                throw new ArgumentException("Creation requires a generated recommendation belonging to this organization and channel.");
            if (source == "ai_assistant_journey" && string.IsNullOrWhiteSpace(journeyID))
                throw new ArgumentException("AI Journey creation requires its original journey.");
            if (!string.IsNullOrWhiteSpace(journeyID))
            {
                if (journey == null || journey.JourneyInstanceID != journeyID ||
                    journey.AccountID != owner || Channel(journey.Channel) != Channel(channel) ||
                    journey.RecommendationID != recommendationID || journey.CreationSource != source ||
                    (!string.IsNullOrWhiteSpace(recommendation.JourneyInstanceID) && recommendation.JourneyInstanceID != journeyID))
                    throw new ArgumentException("The creation recommendation does not match the original journey.");
                actor = journey.CreatedByAccountID;
            }
            return new(source, recommendationID, journeyID, actor);
        }
    }
}
