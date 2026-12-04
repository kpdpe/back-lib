using OpenAI.Models;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public static class OpenAIModels
    {
        public const string Gpt5 = "gpt-5";
        public const string Gpt5Mini = "gpt-5-mini";
        public const string Gpt5Nano = "gpt-5-nano";
        public const string Gpt4oMini = "gpt-4o-mini";

        public const string GptImage1 = "gpt-image-1";
    }

    public static class AIDefaults
    {
        public const string LanguageModel = OpenAIModels.Gpt5Mini;
        public const string FastModel = OpenAIModels.Gpt5Nano;
        public const string HighQualityModel = OpenAIModels.Gpt5;
        public const string CompatibilityLanguageModel = OpenAIModels.Gpt4oMini;
        public const string ImageModel = OpenAIModels.GptImage1;

        public const double Temperature = 0.7;
        public const int MaxOutputTokens = 4000;

        public const int KnowledgeBaseTopK = 6;
        public const int MaxToolRounds = 4;

        public const bool EnableKnowledgeBase = true;
        public const bool EnableTools = true;
    }
}
