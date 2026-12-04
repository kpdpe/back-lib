using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public static class TextResponseCleaner
    {
        public static string CleanText(
            string text)
        {
            if (string.IsNullOrWhiteSpace(
                    text))
            {
                return "";
            }

            text =
                text.Trim();

            // Remove accidental prompt echo
            if (text.StartsWith(
                    "You are ",
                    StringComparison.OrdinalIgnoreCase))
            {
                var split =
                    text.Split(
                        new[]
                        {
                            "\n\n"
                        },
                        StringSplitOptions.RemoveEmptyEntries);

                if (split.Length > 0)
                {
                    return split[
                        split.Length - 1]
                        .Trim();
                }
            }

            return text;
        }
    }
}
