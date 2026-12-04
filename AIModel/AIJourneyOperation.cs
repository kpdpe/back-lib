using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.DataModel.Model.AI;
using ScanPay.Utility.Model;
using ServiceStack.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public class AIJourneyOperation
    {
        private readonly IDbConnectionFactory _dbFactory;
        private readonly AIParameterExtractionService _aiParameterExtractionService;
        private readonly AIRecommendationService _aiRecommendationService;

        public AIJourneyOperation(
            IDbConnectionFactory dbFactory,
            AIParameterExtractionService aiParameterExtractionService,
            AIRecommendationService aiRecommendationService)
        {
            _dbFactory = dbFactory;
            _aiParameterExtractionService = aiParameterExtractionService;
            _aiRecommendationService = aiRecommendationService;
        }

        public async Task<AIJourneyResponse> ProcessHeroJourneyMessageAsync(
            string organizationID,
            string accountID,
            string conversationID,
            string userMessage)
        {
            var journey = await GetOrCreateHeroJourneyStateAsync(
                organizationID,
                accountID,
                conversationID);

            journey.LastUserMessage = userMessage;
            journey.LastUpdatedByAccountID = accountID;
            journey.LastUpdate = DateTime.UtcNow;

            var extraction = await _aiParameterExtractionService
                .ExtractHeroParametersAsync(
                    userMessage,
                    journey.Parameters);

            MergeHeroParameters(
                journey.Parameters,
                extraction);

            journey.MissingParameters =
                AIJourneyParameterHelper.GetMissingParameters(
                    journey.Parameters,
                    AIHeroJourneyDefinition.RequiredParameters);

            if (journey.MissingParameters.Count > 0)
            {
                journey.Stage = AIJourneyStage.Discovery;
                journey.StatusState = AIJourneyStatus.WaitingForUser;

                journey.LastAssistantMessage =
                    BuildNextHeroDiscoveryQuestion(
                        journey.MissingParameters);
            }
            else
            {
                journey.Stage = AIJourneyStage.RecommendStrategy;
                journey.StatusState = AIJourneyStatus.Active;

                journey.LastAssistantMessage =
                    await _aiRecommendationService
                        .GenerateHeroRecommendationAsync(
                            journey.Parameters);
            }

            journey.JourneyCompletionPercent =
                AIJourneyParameterHelper.GetCompletionPercent(
                    journey.Parameters,
                    AIHeroJourneyDefinition.RequiredParameters);

            await SaveJourneyAsync(journey);

            return ToResponse(journey);
        }

        private async Task<AIJourneyStateDb> GetOrCreateHeroJourneyStateAsync(
            string organizationID,
            string accountID,
            string conversationID)
        {
            var existingJourney =
                await GetActiveByConversationIDAsync(conversationID);

            if (existingJourney != null)
            {
                return existingJourney;
            }

            var now = DateTime.UtcNow;

            var newJourney = new AIJourneyStateDb
            {
                JourneyInstanceID = Guid.NewGuid().ToString("N"),
                ConversationID = conversationID,
                OrganizationID = organizationID,
                AccountID = accountID,
                CreatedByAccountID = accountID,
                LastUpdatedByAccountID = accountID,

                JourneyType = AIJourneyType.HelpMeRaiseMoney,
                Stage = AIJourneyStage.Discovery,
                StatusState = AIJourneyStatus.WaitingForUser,

                Parameters = new Dictionary<string, object>(),
                MissingParameters =
                    AIHeroJourneyDefinition.RequiredParameters.ToList(),

                CreateDate = now,
                LastUpdate = now,
                Version = 1,
                JourneyCompletionPercent = 0
            };

            await SaveJourneyAsync(newJourney);

            return newJourney;
        }

        private async Task<AIJourneyStateDb> GetActiveByConversationIDAsync(
            string conversationID)
        {
            using var db = await _dbFactory.OpenAsync();

            return await db.SingleAsync<AIJourneyStateDb>(
                x =>
                    x.ConversationID == conversationID
                    && x.StatusState != AIJourneyStatus.Completed
                    && x.StatusState != AIJourneyStatus.Cancelled
                    && x.StatusState != AIJourneyStatus.Failed);
        }

        private async Task SaveJourneyAsync(
            AIJourneyStateDb journey)
        {
            using var db = await _dbFactory.OpenAsync();

            journey.LastUpdate = DateTime.UtcNow;
            journey.Version++;

            await db.SaveAsync(journey);
        }

        private static void MergeHeroParameters(
            Dictionary<string, object> parameters,
            AIHeroParameterExtraction extraction)
        {
            if (extraction == null)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(extraction.FundraisingPurpose))
            {
                parameters[AIJourneyParameter.FundraisingPurpose] =
                    extraction.FundraisingPurpose;
            }

            if (extraction.GoalAmount.HasValue)
            {
                parameters[AIJourneyParameter.GoalAmount] =
                    extraction.GoalAmount.Value;
            }

            if (!string.IsNullOrWhiteSpace(extraction.Deadline))
            {
                parameters[AIJourneyParameter.Deadline] =
                    extraction.Deadline;
            }

            if (extraction.Audience != null &&
                extraction.Audience.Count > 0)
            {
                parameters[AIJourneyParameter.Audience] =
                    extraction.Audience;
            }

            if (!string.IsNullOrWhiteSpace(extraction.GivingModel))
            {
                parameters[AIJourneyParameter.GivingModel] =
                    extraction.GivingModel;
            }
        }

        private static string BuildNextHeroDiscoveryQuestion(
            List<string> missingParameters)
        {
            var questions = new List<string>();

            foreach (var parameter in missingParameters.Take(2))
            {
                switch (parameter)
                {
                    case AIJourneyParameter.FundraisingPurpose:
                        questions.Add("What are you raising money for?");
                        break;

                    case AIJourneyParameter.GoalAmount:
                        questions.Add("About how much are you hoping to raise?");
                        break;

                    case AIJourneyParameter.Deadline:
                        questions.Add("Is there a deadline or target date?");
                        break;

                    case AIJourneyParameter.Audience:
                        questions.Add("Who do you expect will support this most — existing donors, local community, sponsors, event attendees, or friends and family?");
                        break;

                    case AIJourneyParameter.GivingModel:
                        questions.Add("Should this be a one-time fundraiser, or would you like to encourage monthly recurring gifts too?");
                        break;
                }
            }

            return string.Join(" ", questions);
        }

        private static AIJourneyResponse ToResponse(
            AIJourneyStateDb journey)
        {
            return new AIJourneyResponse
            {
                JourneyInstanceID = journey.JourneyInstanceID,
                ConversationID = journey.ConversationID,
                OrganizationID = journey.OrganizationID,
                AccountID = journey.AccountID,

                JourneyType = journey.JourneyType,
                Stage = journey.Stage,
                StatusState = journey.StatusState,

                Message = journey.LastAssistantMessage,
                Parameters = journey.Parameters,
                MissingParameters = journey.MissingParameters,
                JourneyCompletionPercent = journey.JourneyCompletionPercent
            };
        }

        public static List<string> GetMissingParameters(
            Dictionary<string, object> parameters,
            List<string> requiredParameters)
        {
            return requiredParameters
                .Where(parameter =>
                    !parameters.ContainsKey(parameter) ||
                    parameters[parameter] == null ||
                    string.IsNullOrWhiteSpace(parameters[parameter].ToString()))
                .ToList();
        }
    }
}
