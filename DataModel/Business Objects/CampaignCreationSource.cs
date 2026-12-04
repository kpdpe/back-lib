using System;
namespace ScanPay.DataModel.Model
{
    public static class CampaignCreationSource
    {
        // Missing metadata on old callers is deliberately unknown, never inferred from content.
        public static string? Normalize(string? source)
        {
            if (string.IsNullOrWhiteSpace(source)) return null;
            return source switch {
                "expert" => source,
                "ai_guided" => source,
                "ai_assistant_journey" => source,
                "onboarding_ai_recommendation" => source,
                _ => throw new ArgumentException("Unsupported creation source.")
            };
        }
    }
}
