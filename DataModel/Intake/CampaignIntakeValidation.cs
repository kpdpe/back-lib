using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using ScanPay.Utility.Model;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataModel.Model
{
    public static class CampaignIntakeValidation
    {
        private static readonly string[] Types = { "Text", "LongText", "List", "SingleChoice", "MultipleChoice", "Boolean", "Phone", "Email", "Address", "Numeric" };
        private static readonly string[] AddressParts = { "street", "unit", "city", "region", "postal_code", "country" };

        public static void ValidateConfiguration(CampaignIntakeConfiguration configuration)
        {
            if (configuration.Fields == null || configuration.Fields.Count > 20 || configuration.Fields.Count(field => field?.Required == true) > 10)
                throw ResponseStatusFactory.BadRequest("Use at most 20 questions and 10 required questions.");
            if (Encoding.UTF8.GetByteCount(JsonConvert.SerializeObject(configuration)) > 32768)
                throw ResponseStatusFactory.BadRequest("The question configuration is too large.");
            var ids = new HashSet<string>();
            foreach (var field in configuration.Fields)
            {
                if (field == null || !Guid.TryParse(field.DataFieldID, out _) || !ids.Add(field.DataFieldID) || !Types.Contains(field.Type))
                    throw ResponseStatusFactory.BadRequest("Each question needs a unique identifier and supported type.");
                var condition = field.IntakeCondition;
                if (condition != null)
                {
                    if (condition.MinimumAmount < 0 || !new[] { "both", "onetime", "recurring", "monthly" }.Contains(condition.Frequency))
                        throw ResponseStatusFactory.BadRequest("Invalid question eligibility.");
                    if (!string.IsNullOrEmpty(condition.DependsOn))
                    {
                        var parent = configuration.Fields.FirstOrDefault(item => item.DataFieldID == condition.DependsOn);
                        if (parent == null || parent == field || parent.Type != "Boolean" || parent.RequireTrue ||
                            !string.IsNullOrEmpty(parent.IntakeCondition?.DependsOn))
                            throw ResponseStatusFactory.BadRequest("Conditional questions must refer to a top-level yes/no question.");
                    }
                }
                CheckText(field.Label, 160, true);
                CheckText(field.HelpText, 500, false);
                CheckText(field.Placeholder, 160, false);
                var description = field.Label + " " + field.HelpText + " " + field.Placeholder;
                if (Regex.IsMatch(description, @"\b(ssn|social security|passport|driver.?s licen[cs]e|credit card|card number|cvv|cvc|password|bank account|routing number|diagnosis|medical history|health record|marketing consent|sms consent|email opt.in)\b", RegexOptions.IgnoreCase))
                    throw ResponseStatusFactory.BadRequest("Do not request sensitive credentials, medical information, government identifiers, or marketing consent through custom questions.");
                if (field.DisplayOrder < 1 || field.MinLen < 0 || field.MaxLen < 1 || field.MaxLen > 2000 || field.MinLen > field.MaxLen || field.MinNumber > field.MaxNumber)
                    throw ResponseStatusFactory.BadRequest("Question validation limits are invalid.");
                if (!string.IsNullOrWhiteSpace(field.Regex))
                    throw ResponseStatusFactory.BadRequest("Custom validation expressions are not supported for campaign questions.");
                if (new[] { "List", "SingleChoice", "MultipleChoice" }.Contains(field.Type))
                {
                    if (field.ListItems == null || field.ListItems.Count < 1 || field.ListItems.Count > 30 ||
                        field.ListItems.Any(option => option == null) || field.ListItems.Select(option => option.ListItemText).Distinct().Count() != field.ListItems.Count)
                        throw ResponseStatusFactory.BadRequest("Provide between 1 and 30 unique options.");
                    foreach (var option in field.ListItems) CheckText(option.ListItemText, 160, true);
                }
                field.Source = "campaign";
                field.PrivateID = "";
                field.PrivacyState = "public";
                field.DataExt = "";
                field.DataExtType = "";
            }
        }

        private static void CheckText(string text, int maximum, bool required)
        {
            if ((required && string.IsNullOrWhiteSpace(text)) || (text?.Length ?? 0) > maximum || (text?.IndexOfAny(new[] { '<', '>' }) ?? -1) >= 0)
                throw ResponseStatusFactory.BadRequest("Question text must be plain text within the allowed length.");
        }

        public static List<DataFieldItem> ValidateAnswers(CampaignIntakeConfiguration? configuration, List<DataFieldItem> submitted, decimal amount = 0, string frequency = "onetime")
        {
            submitted ??= new();
            if (submitted.Count > 20 || Encoding.UTF8.GetByteCount(JsonConvert.SerializeObject(submitted)) > 32768)
                throw ResponseStatusFactory.BadRequest("The additional information is too large.");
            var fields = configuration?.Enabled == true ? configuration.Fields.Where(field => field.Enabled && (field.IntakeCondition == null || field.IntakeCondition.Eligible(amount, frequency))).ToList() : new List<DataField>();
            var eligibleIds = fields.Select(field => field.DataFieldID).ToHashSet();
            fields = fields.Where(field => string.IsNullOrEmpty(field.IntakeCondition?.DependsOn) ||
                (eligibleIds.Contains(field.IntakeCondition.DependsOn) && submitted.Any(answer =>
                    answer != null && answer.DataFieldID == field.IntakeCondition.DependsOn &&
                    bool.TryParse(answer.Data, out var selected) && selected))).ToList();
            if (submitted.Any(answer => answer == null || !fields.Any(field => field.DataFieldID == answer.DataFieldID)) ||
                submitted.GroupBy(answer => answer.DataFieldID).Any(group => group.Count() > 1))
                throw ResponseStatusFactory.BadRequest("The additional information contains unknown or duplicate questions.");
            var result = new List<DataFieldItem>();
            foreach (var field in fields)
            {
                var value = submitted.FirstOrDefault(answer => answer.DataFieldID == field.DataFieldID)?.Data?.Trim() ?? "";
                if (string.IsNullOrEmpty(value))
                {
                    if (field.Required) throw ResponseStatusFactory.BadRequest("Complete all required additional questions.");
                    continue;
                }
                if (value.Length > 3000) throw ResponseStatusFactory.BadRequest("An additional answer is too long.");
                if (field.Type == "Address" || field.Type == "MultipleChoice")
                {
                    JToken token;
                    try { token = JToken.Parse(value); }
                    catch (JsonException) { throw ResponseStatusFactory.BadRequest("Invalid structured answer."); }
                    if (field.Type == "Address")
                    {
                        if (token is not JObject address || address.Properties().Any(property => !AddressParts.Contains(property.Name) || property.Value.Type != JTokenType.String || property.Value.ToString().Length > 200))
                            throw ResponseStatusFactory.BadRequest("Enter a valid address.");
                        bool empty = AddressParts.All(part => string.IsNullOrWhiteSpace(address[part]?.ToString()));
                        if (empty && !field.Required) continue;
                        if (AddressParts.Where(part => part != "unit").Any(part => string.IsNullOrWhiteSpace(address[part]?.ToString())))
                            throw ResponseStatusFactory.BadRequest("Complete the required address fields.");
                    }
                    else
                    {
                        if (token is not JArray choices || choices.Count > 30 || choices.Any(choice => choice.Type != JTokenType.String || !field.ListItems.Any(option => option.ListItemText == choice.ToString())) || choices.Select(choice => choice.ToString()).Distinct().Count() != choices.Count || (field.Required && choices.Count == 0))
                            throw ResponseStatusFactory.BadRequest("Select valid choices for the additional question.");
                    }
                }
                else if (field.Type == "Boolean")
                {
                    if (!bool.TryParse(value, out var answer) || (field.Required && field.RequireTrue && !answer))
                        throw ResponseStatusFactory.BadRequest("Complete the required acknowledgment.");
                }
                else
                {
                    var canonical = JsonConvert.DeserializeObject<DataField>(JsonConvert.SerializeObject(field))!;
                    if (field.Type == "LongText") canonical.Type = "Text";
                    if (field.Type == "SingleChoice") canonical.Type = "List";
                    canonical.MaxLen ??= field.Type == "LongText" ? 2000 : 500;
                    if (value.Length > canonical.MaxLen) throw ResponseStatusFactory.BadRequest("An additional answer is too long.");
                    if (field.Type == "Phone")
                    {
                        if (!Regex.IsMatch(value, @"^\+?[0-9 ()\-.]{7,30}$")) throw ResponseStatusFactory.BadRequest("Enter a valid phone number.");
                        canonical.Type = "Text";
                    }
                    AdditionalInformationValidator.Validate(new[] { canonical }, new[] { new DataFieldItem { DataFieldID = field.DataFieldID, Data = value } });
                }
                result.Add(new DataFieldItem { DataFieldID = field.DataFieldID, Label = field.Label, Type = field.Type, Required = field.Required, Data = value });
            }
            return result;
        }
    }
}
