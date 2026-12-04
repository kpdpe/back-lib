using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ScanPay.DataModel.Model
{
    public abstract class JourneyDefinitionBase :
        IJourneyDefinition
    {
        public abstract string JourneyType { get; }

        public abstract string DraftType { get; }

        public abstract string RecommendationResultType { get; }

        public abstract string DraftReviewResultType { get; }

        public abstract string PublishSuccessResultType { get; }

        public abstract string PublishFailedResultType { get; }

        /*
         * Public properties satisfy IJourneyDefinition while preserving
         * the existing protected GetFormTitle/GetFormDescription override
         * pattern used by channel definitions.
         */
        public virtual string FormTitle =>
            GetFormTitle();

        public virtual string FormDescription =>
            GetFormDescription();

        /*
         * Action executed after intake validation succeeds.
         * Each channel definition supplies its own post-intake action.
         */
        public abstract string PostIntakeAction { get; }

        /*
         * UI action returned to the frontend with the dynamic form.
         * All fundraising channels use the same shared intake submission
         * action unless a definition explicitly overrides it.
         */
        public virtual string SubmitAction =>
            GetSubmitAction();

        public virtual List<string> RequiredParameters =>
            (GetParameterDefinitions() ??
             Array.Empty<JourneyParameterDefinition>())
            .Where(definition =>
                definition != null &&
                definition.Required &&
                !string.IsNullOrWhiteSpace(
                    definition.Name))
            .Select(definition =>
                definition.Name)
            .Distinct(
                StringComparer.OrdinalIgnoreCase)
            .ToList();

        public abstract IReadOnlyList<JourneyParameterDefinition>
            GetParameterDefinitions();

        public virtual void ApplyDefaults(
            IDictionary<string, object?> parameters)
        {
            ArgumentNullException.ThrowIfNull(
                parameters);

            var definitions =
                GetParameterDefinitions() ??
                Array.Empty<JourneyParameterDefinition>();

            foreach (var definition in definitions)
            {
                if (definition == null ||
                    string.IsNullOrWhiteSpace(
                        definition.Name))
                {
                    continue;
                }

                /*
                 * A default is applied only when the parameter
                 * has never been supplied.
                 *
                 * An existing null or blank value may represent
                 * an explicit form submission and should be
                 * handled by validation instead.
                 */
                var parameterExists =
                    TryGetValueIgnoreCase(
                        parameters,
                        definition.Name,
                        out _);

                if (parameterExists)
                {
                    continue;
                }

                if (definition.DefaultValue == null)
                {
                    continue;
                }

                SetValueIgnoreCase(
                    parameters,
                    definition.Name,
                    definition.DefaultValue);
            }
        }


        public virtual IReadOnlyList<string>
            GetMissingRequiredParameters(
                IDictionary<string, object?> parameters)
        {
            ArgumentNullException.ThrowIfNull(
                parameters);

            var missing =
                new List<string>();

            var definitions =
                GetParameterDefinitions() ??
                Array.Empty<JourneyParameterDefinition>();

            foreach (var definition in definitions)
            {
                if (definition == null ||
                    !definition.Required ||
                    string.IsNullOrWhiteSpace(
                        definition.Name))
                {
                    continue;
                }

                var found =
                    TryGetValueIgnoreCase(
                        parameters,
                        definition.Name,
                        out object? value);

                var hasValue =
                    found &&
                    value != null &&
                    HasMeaningfulValue(
                        definition,
                        value);

                if (!hasValue)
                {
                    missing.Add(
                        definition.Name);
                }
            }

            return missing;
        }
        public virtual JourneyParameterValidationResult Validate(
            IDictionary<string, object?> parameters)
        {
            ArgumentNullException.ThrowIfNull(
                parameters);

            var result =
                new JourneyParameterValidationResult();

            var definitions =
                GetParameterDefinitions() ??
                Array.Empty<JourneyParameterDefinition>();

            foreach (var definition in definitions)
            {
                if (definition == null ||
                    string.IsNullOrWhiteSpace(
                        definition.Name))
                {
                    continue;
                }

                var found =
                    TryGetValueIgnoreCase(
                        parameters,
                        definition.Name,
                        out object? value);

                var hasValue =
                    found &&
                    value != null &&
                    HasMeaningfulValue(
                        definition,
                        value);

                if (definition.Required &&
                    !hasValue)
                {
                    result.Errors[definition.Name] =
                        GetRequiredFieldError(
                            definition);

                    continue;
                }

                if (!hasValue ||
                    value == null)
                {
                    continue;
                }

                ValidateField(
                    definition,
                    value,
                    result);
            }

            ValidateJourney(
                parameters,
                result);

            return result;
        }


        public virtual JourneyUIResponse BuildInputUI(
            IDictionary<string, object?> parameters)
        {
            parameters ??=
                new Dictionary<string, object?>(
                    StringComparer.OrdinalIgnoreCase);

            var definitions =
                GetParameterDefinitions() ??
                Array.Empty<JourneyParameterDefinition>();

            var fields =
                definitions
                    .Where(definition =>
                        definition != null &&
                        definition.IncludeInForm)
                    .OrderBy(definition =>
                        definition.DisplayOrder)
                    .Select(definition =>
                        new JourneyFormField
                        {
                            Name =
                                definition.Name,

                            Label =
                                definition.Label,

                            Type =
                                definition.FieldType,

                            Required =
                                definition.Required,

                            DisplayOrder =
                                definition.DisplayOrder,

                            DefaultValue =
                                definition.DefaultValue,

                            Placeholder =
                                definition.Placeholder,

                            HelpText =
                                definition.HelpText,

                            Options =
                                definition.Options,

                            Validation =
                                definition.Validation,

                            Value =
                                parameters.TryGetValue(
                                    definition.Name,
                                    out var value)
                                    ? value
                                    : definition.DefaultValue
                        })
                    .ToList();

            return new JourneyUIResponse
            {
                SchemaVersion =
                    "1.0",

                Type =
                    JourneyUIType.Form,

                ID =
                    $"{JourneyType}-intake",

                Title =
                    GetFormTitle(),

                Description =
                    GetFormDescription(),

                SubmitAction =
                    GetSubmitAction(),

                SubmitLabel =
                    GetSubmitLabel(),

                Fields =
                    fields
            };
        }

        protected virtual string GetFormTitle()
        {
            return "Tell us what you need";
        }

        protected virtual string GetFormDescription()
        {
            return "Complete the details below to continue.";
        }

        protected virtual string GetSubmitLabel()
        {
            return "Continue";
        }

        /// <summary>
        /// Returns the action identifier sent to the frontend with the form.
        /// The frontend keeps this value with the journey block and uses it
        /// when the form component emits the collected field values.
        /// </summary>
        protected virtual string GetSubmitAction()
        {
            return
                JourneyActionType.SubmitJourneyIntake;
        }

        protected virtual void ValidateJourney(
            IDictionary<string, object?> parameters,
            JourneyParameterValidationResult result)
        {
        }

        protected virtual void ValidateField(
            JourneyParameterDefinition definition,
            object value,
            JourneyParameterValidationResult result)
        {
            if (definition?.Validation == null ||
                result == null)
            {
                return;
            }

            var validation =
                definition.Validation;

            if (value is string text)
            {
                var normalizedText =
                    text.Trim();

                if (validation.MinLength.HasValue &&
                    normalizedText.Length <
                    validation.MinLength.Value)
                {
                    result.Errors[definition.Name] =
                        GetValidationError(
                            definition,
                            $"Enter at least " +
                            $"{validation.MinLength.Value} characters.");

                    return;
                }

                if (validation.MaxLength.HasValue &&
                    normalizedText.Length >
                    validation.MaxLength.Value)
                {
                    result.Errors[definition.Name] =
                        GetValidationError(
                            definition,
                            $"Enter no more than " +
                            $"{validation.MaxLength.Value} characters.");

                    return;
                }
            }

            if ((validation.Min.HasValue ||
                 validation.Max.HasValue) &&
                TryConvertToDecimal(
                    value,
                    out var numericValue))
            {
                if (validation.Min.HasValue &&
                    numericValue <
                    validation.Min.Value)
                {
                    result.Errors[definition.Name] =
                        GetValidationError(
                            definition,
                            $"Enter a value of at least " +
                            $"{validation.Min.Value}.");

                    return;
                }

                if (validation.Max.HasValue &&
                    numericValue >
                    validation.Max.Value)
                {
                    result.Errors[definition.Name] =
                        GetValidationError(
                            definition,
                            $"Enter a value no greater than " +
                            $"{validation.Max.Value}.");
                }
            }
        }

        protected static bool HasMeaningfulValue(
            JourneyParameterDefinition definition,
            object value)
        {
            if (definition?.HasValue != null)
            {
                return definition.HasValue(
                    value);
            }

            if (value == null)
                return false;

            if (value is string text)
            {
                return !string.IsNullOrWhiteSpace(
                    text);
            }

            if (value is ICollection collection)
            {
                return collection.Count > 0;
            }

            // False and zero are submitted values.
            // Validation decides whether they are acceptable.
            return true;
        }

        protected static bool TryGetValueIgnoreCase(
            IDictionary<string, object?> parameters,
            string parameterName,
            out object? value)
        {
            value = null;

            if (parameters == null ||
                string.IsNullOrWhiteSpace(
                    parameterName))
            {
                return false;
            }

            if (parameters.TryGetValue(
                    parameterName,
                    out value))
            {
                return true;
            }

            foreach (var entry in parameters)
            {
                if (!string.Equals(
                        entry.Key,
                        parameterName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                value =
                    entry.Value;

                return true;
            }

            return false;
        }

        protected static void SetValueIgnoreCase(
            IDictionary<string, object?> parameters,
            string parameterName,
            object value)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(
                    nameof(parameters));
            }

            if (string.IsNullOrWhiteSpace(
                    parameterName))
            {
                return;
            }

            var existingKey =
                parameters.Keys.FirstOrDefault(
                    key => string.Equals(
                        key,
                        parameterName,
                        StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(
                    existingKey))
            {
                parameters[existingKey] =
                    value;

                return;
            }

            parameters[parameterName] =
                value;
        }

        private static string GetRequiredFieldError(
            JourneyParameterDefinition definition)
        {
            if (!string.IsNullOrWhiteSpace(
                    definition?.Validation?.ErrorMessage))
            {
                return definition.Validation.ErrorMessage;
            }

            var label =
                !string.IsNullOrWhiteSpace(
                    definition?.Label)
                    ? definition.Label
                    : definition?.Name;

            return $"{label} is required.";
        }

        private static string GetValidationError(
            JourneyParameterDefinition definition,
            string fallback)
        {
            return !string.IsNullOrWhiteSpace(
                    definition?.Validation?.ErrorMessage)
                ? definition.Validation.ErrorMessage
                : fallback;
        }

        private static bool TryConvertToDecimal(
            object value,
            out decimal result)
        {
            result = 0;

            if (value == null)
                return false;

            switch (value)
            {
                case decimal decimalValue:
                    result = decimalValue;
                    return true;

                case int intValue:
                    result = intValue;
                    return true;

                case long longValue:
                    result = longValue;
                    return true;

                case double doubleValue:
                    result = Convert.ToDecimal(
                        doubleValue);
                    return true;

                case float floatValue:
                    result = Convert.ToDecimal(
                        floatValue);
                    return true;
            }

            var text =
                value.ToString()?
                    .Replace(
                        "$",
                        string.Empty)
                    .Replace(
                        ",",
                        string.Empty)
                    .Trim();

            return decimal.TryParse(
                text,
                NumberStyles.Number |
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out result);
        }

        public virtual void ValidateSubmittedFields(
            IDictionary<string, object?> submittedParameters)
        {
            ArgumentNullException.ThrowIfNull(
                submittedParameters);

            var allowedFields =
                (GetParameterDefinitions() ??
                 Array.Empty<JourneyParameterDefinition>())
                .Where(definition =>
                    definition != null &&
                    definition.IncludeInForm &&
                    !string.IsNullOrWhiteSpace(
                        definition.Name))
                .Select(definition =>
                    definition.Name)
                .ToHashSet(
                    StringComparer.OrdinalIgnoreCase);

            foreach (var parameter in submittedParameters)
            {
                if (string.IsNullOrWhiteSpace(
                        parameter.Key))
                {
                    continue;
                }

                if (allowedFields.Contains(
                        parameter.Key))
                {
                    continue;
                }

                throw ResponseStatusException
                    .ResponseStatusFactory
                    .BadRequest(
                        $"Unknown journey intake field " +
                        $"'{parameter.Key}'.");
            }
        }

        public virtual string GetStartMessage(
            IDictionary<string, object?> parameters)
        {
            var missing =
                GetMissingRequiredParameters(
                    parameters);

            if (missing == null ||
                missing.Count == 0)
            {
                return
                    "I have the details needed to continue.";
            }

            return
                "Complete the form below to get started.";
        }

        public virtual string GetLegacyStartMessage(
            IDictionary<string, object?> parameters)
        {
            var missing =
                GetMissingRequiredParameters(
                    parameters);

            if (missing == null ||
                missing.Count == 0)
            {
                return
                    "I have the details needed to continue.";
            }

            return
                "Tell me the remaining details so I can continue.";
        }
    }
}
