using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public static class Slug
    {
        public static string Create(string input, int maxLen = 80)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "campaign";

            input = input.Trim().ToLowerInvariant();

            // Common normalizations
            input = input.Replace("&", " and ");
            input = input.Replace("'", "");   // remove apostrophes

            // Remove diacritics (é -> e)
            input = RemoveDiacritics(input);

            // Replace non-alphanumeric with hyphen
            input = Regex.Replace(input, @"[^a-z0-9]+", "-");

            // Collapse multiple hyphens and trim
            input = Regex.Replace(input, @"-+", "-").Trim('-');

            if (input.Length == 0)
                input = "campaign";

            if (input.Length > maxLen)
                input = input[..maxLen].Trim('-');

            return input;
        }

        private static string RemoveDiacritics(string text)
        {
            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(normalized.Length);

            foreach (var ch in normalized)
            {
                var uc = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != System.Globalization.UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}