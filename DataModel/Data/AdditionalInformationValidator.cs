using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataModel.Model
{
    public static class AdditionalInformationValidator
    {
        // Canonical field metadata comes from the server, never from the checkout client.
        public static List<DataFieldItem> Validate(IEnumerable<DataField> definitions, IEnumerable<DataFieldItem>? answers)
        {
            var fields = definitions.GroupBy(field => field.DataFieldID).Select(group => group.First()).ToList();
            var submitted = (answers ?? Array.Empty<DataFieldItem>()).ToList();
            if (submitted.Any(answer => answer == null) ||
                submitted.GroupBy(answer => answer.DataFieldID).Any(group => group.Count() > 1) ||
                submitted.Any(answer => !fields.Any(field => field.DataFieldID == answer.DataFieldID)))
                throw ResponseStatusFactory.BadRequest("The additional information contains an unknown or duplicate field.");

            var result = new List<DataFieldItem>();
            foreach (var field in fields)
            {
                var answer = submitted.FirstOrDefault(item => item.DataFieldID == field.DataFieldID);
                var value = answer?.Data?.Trim() ?? "";
                if (string.IsNullOrEmpty(value))
                {
                    if (field.Required) throw ResponseStatusFactory.BadRequest($"{field.Label} is required.");
                    continue;
                }
                ValidateValue(field, value);
                var option = field.ListItems?.FirstOrDefault(item => item.ListItemText == value);
                result.Add(new DataFieldItem {
                    DataFieldID = field.DataFieldID, PrivateID = field.PrivateID,
                    Label = field.Label, Type = field.Type, Required = field.Required, Data = value,
                    DataExt = option?.DataExt ?? field.DataExt,
                    DataExtType = option?.DataExtType ?? field.DataExtType,
                });
            }
            return result;
        }

        private static void ValidateValue(DataField field, string value)
        {
            bool valid = true;
            switch (field.Type)
            {
                case "Text":
                    valid = (!field.MinLen.HasValue || value.Length >= field.MinLen) &&
                            (!field.MaxLen.HasValue || value.Length <= field.MaxLen);
                    break;
                case "Boolean":
                    valid = bool.TryParse(value, out _);
                    break;
                case "Numeric":
                case "Number":
                    valid = decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var number) &&
                            (!field.MinNumber.HasValue || number >= field.MinNumber) &&
                            (!field.MaxNumber.HasValue || number <= field.MaxNumber);
                    break;
                case "Date":
                    valid = DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var date) &&
                            (!field.MinDate.HasValue || date.Date >= field.MinDate.Value.Date) &&
                            (!field.MaxDate.HasValue || date.Date <= field.MaxDate.Value.Date);
                    break;
                case "Time":
                    valid = DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var time) &&
                            (!field.MinTimeOfDay.HasValue || time.TimeOfDay >= field.MinTimeOfDay.Value.TimeOfDay) &&
                            (!field.MaxTimeOfDay.HasValue || time.TimeOfDay <= field.MaxTimeOfDay.Value.TimeOfDay);
                    break;
                case "List":
                    valid = field.ListItems?.Any(option => option.ListItemText == value) == true;
                    break;
            }
            string pattern = field.Type == "Email" ? DataField.REGEX_EMAIL :
                             field.Type == "Phone" ? DataField.REGEX_PHONE : field.Regex;
            if (valid && !string.IsNullOrWhiteSpace(pattern))
            {
                try { valid = Regex.IsMatch(value, pattern, RegexOptions.None, TimeSpan.FromMilliseconds(250)); }
                catch (ArgumentException) { valid = false; }
                catch (RegexMatchTimeoutException) { valid = false; }
            }
            if (!valid) throw ResponseStatusFactory.BadRequest($"Enter a valid value for {field.Label}.");
        }
    }
}
