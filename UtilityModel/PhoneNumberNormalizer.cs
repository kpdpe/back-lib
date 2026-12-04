using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PhoneNumbers;

namespace ScanPay.Utility.Model
{
    public static class PhoneNumberNormalizer
    {
        private static readonly PhoneNumberUtil PhoneUtil =
            PhoneNumberUtil.GetInstance();

        public static string ToE164(
            string phoneNumber,
            string defaultRegion = "US")
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                throw new ArgumentException(
                    "Phone number is required.",
                    nameof(phoneNumber));
            }

            PhoneNumber parsed;

            try
            {
                parsed = PhoneUtil.Parse(
                    phoneNumber.Trim(),
                    defaultRegion.ToUpperInvariant());
            }
            catch (NumberParseException ex)
            {
                throw new ArgumentException(
                    "Phone number could not be parsed.",
                    nameof(phoneNumber),
                    ex);
            }

            if (!PhoneUtil.IsValidNumber(parsed))
            {
                throw new ArgumentException(
                    "Phone number is not valid.",
                    nameof(phoneNumber));
            }

            if (parsed.HasExtension)
            {
                throw new ArgumentException(
                    "SMS phone numbers cannot include extensions.",
                    nameof(phoneNumber));
            }

            return PhoneUtil.Format(
                parsed,
                PhoneNumberFormat.E164);
        }
    }
}
