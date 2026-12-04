using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Processor.Model
{
    public static class CustomerKeys
    {
        public static string BuildCustomerIdentityKey(string runway, string normalizedEmail)
        {
            runway = (runway ?? string.Empty).Trim().ToLowerInvariant();
            normalizedEmail = FormatValue.NormalizeEmail(normalizedEmail);

            return $"{runway}#{normalizedEmail}";
        }

        public static string BuildIdentityPlatformCustomerID(string runway, string normalizedEmail)
        {
            return $"IDENTITY#{BuildCustomerIdentityKey(runway, normalizedEmail)}";
        }
    }
}
