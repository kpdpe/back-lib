using Enyim.Caching.Memcached.Protocol.Text;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public class AIParameterExtractionService
    {
        private readonly ChatOperation _chatOperation;

        public AIParameterExtractionService(
            ChatOperation chatOperation)
        {
            _chatOperation = chatOperation;
        }

        public async Task<AIHeroParameterExtraction>
            ExtractHeroParametersAsync(
                string userMessage,
                Dictionary<string, object> currentParameters)
        {
            var prompt = BuildHeroExtractionPrompt(
                userMessage,
                currentParameters);

            var response =
                await _chatOperation.GetCompletionAsync(
                    prompt);

            if (string.IsNullOrWhiteSpace(response))
            {
                return new AIHeroParameterExtraction();
            }

            try
            {
                return JsonConvert
                    .DeserializeObject<AIHeroParameterExtraction>(
                        response)
                    ?? new AIHeroParameterExtraction();
            }
            catch
            {
                return new AIHeroParameterExtraction();
            }
        }

        private static string BuildHeroExtractionPrompt(
            string userMessage,
            Dictionary<string, object> currentParameters)
        {
            var existingParameters =
                JsonConvert.SerializeObject(
                    currentParameters,
                    Formatting.Indented);

            return $@"
                    You are an AI extraction engine.

                    Extract fundraising journey parameters
                    from the user message.

                    Return ONLY valid JSON.

                    Do not explain anything.

                    Existing parameters:
                    {existingParameters}

                    User message:
                    {userMessage}

                    Schema:
                    {{
                      ""purpose"": string | null,
                      ""goal_amount"": number | null,
                      ""deadline"": string | null,
                      ""audience"": string[] | null,
                      ""giving_model"": string | null
                    }}

                    Rules:
                    - Extract only clearly stated information.
                    - Do not invent values.
                    - Convert dollar amounts to numbers.
                    - Normalize giving_model to:
                      ""one_time"",
                      ""recurring"",
                      ""both""
                    - Return null if missing.
                    ";
        }
    }
}