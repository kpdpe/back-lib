using ScanPay.DataModel.Model;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public interface IJourneyDefinition
    {
        string JourneyType { get; }

        string DraftType { get; }

        List<string> RequiredParameters { get; }

        string RecommendationResultType { get; }

        string DraftReviewResultType { get; }

        string PublishSuccessResultType { get; }

        string PublishFailedResultType { get; }

        IReadOnlyList<JourneyParameterDefinition>
            GetParameterDefinitions();

        void ApplyDefaults(
            IDictionary<string, object?> parameters);

        IReadOnlyList<string> GetMissingRequiredParameters(
            IDictionary<string, object?> parameters);

        JourneyParameterValidationResult Validate(
            IDictionary<string, object?> parameters);

        JourneyUIResponse BuildInputUI(
            IDictionary<string, object?> parameters);

        void ValidateSubmittedFields(
            IDictionary<string, object?> submittedParameters);

        string GetStartMessage(
            IDictionary<string, object?> parameters);

        string GetLegacyStartMessage(
            IDictionary<string, object?> parameters);

        string FormTitle { get; }

        string FormDescription { get; }

        string PostIntakeAction { get; }

    }
}