using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Processor.Model
{
    public static class AccountIdentityResolver
    {
        private const string ExternalPrefix = "EXT#";

        public static string NormalizeEmail(string email)
        {
            return string.IsNullOrWhiteSpace(email)
                ? string.Empty
                : email.Trim().ToLowerInvariant();
        }

        public static string ResolveCanonicalAccountID(string accountID, string email)
        {
            if (!string.IsNullOrWhiteSpace(accountID))
            {
                return accountID.Trim();
            }

            var normalizedEmail = NormalizeEmail(email);
            if (string.IsNullOrWhiteSpace(normalizedEmail))
            {
                throw ResponseStatusFactory.BadRequest("Either AccountID or Email is required.");
            }

            return $"{ExternalPrefix}{normalizedEmail}";
        }

        public static bool IsExternalAccountID(string accountID)
        {
            return !string.IsNullOrWhiteSpace(accountID) &&
                   accountID.StartsWith(ExternalPrefix, StringComparison.OrdinalIgnoreCase);
        }
    }
}
