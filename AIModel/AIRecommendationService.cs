using Enyim.Caching.Memcached.Protocol.Text;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public class AIRecommendationService
    {
        private readonly ChatOperation _chatOperation;

        public AIRecommendationService(
            ChatOperation chatOperation)
        {
            _chatOperation = chatOperation;
        }

        public async Task<string>
            GenerateHeroRecommendationAsync(
                Dictionary<string, object> parameters)
        {
            var prompt =
                BuildHeroRecommendationPrompt(
                    parameters);

            var response =
                await _chatOperation
                    .GetCompletionAsync(
                        prompt);

            return string.IsNullOrWhiteSpace(response)
                ? "I have enough information to recommend a fundraising strategy."
                : response;
        }

        private static string
            BuildHeroRecommendationPrompt(
                Dictionary<string, object> parameters)
        {
            var parameterJson =
                JsonConvert.SerializeObject(
                    parameters,
                    Formatting.Indented);

            return $@"
            You are GiveAnywhere's nonprofit fundraising assistant.

            A nonprofit user has completed a fundraising intake journey.

            Based on the collected information,
            recommend a fundraising strategy.

            Parameters:
            {parameterJson}

            Provide:
            1. Recommended fundraiser type
            2. Suggested campaign name
            3. Suggested donation tiers
            4. Suggested campaign duration
            5. Messaging recommendation
            6. Clear next step

            Keep the tone simple, helpful,
            and friendly for low-tech nonprofit staff.

            Avoid jargon.

            Keep response under 200 words.
            ";
        }
    }
}
