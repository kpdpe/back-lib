using Amazon.Lambda.Core;
using GeoTimeZone;
using Newtonsoft.Json.Linq;
using NodaTime;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TimeZoneConverter;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Utility.Model
{
    public class DayOfWeekAndWeekNumber
    {
        public DayOfWeek DayOfWeek { get; }

        public int WeekNumber { get; }

        public DayOfWeekAndWeekNumber(DayOfWeek dayOfWeek, int weekNumber)
        {
            DayOfWeek = dayOfWeek;
            WeekNumber = weekNumber;
        }
    }

    public static class FormatValue
    {
        public static string? Reverse(string text)
        {
            if (text == null) return null;

            char[] array = text.ToCharArray();
            Array.Reverse(array);
            return new String(array);
        }

        public static string PadLeadingZero(string stringToPad, int outputLength)
        {
            string padLeadingZeros = stringToPad;
            padLeadingZeros = padLeadingZeros.PadLeft(outputLength, '0');

            return padLeadingZeros;
        }

        public static bool GetBool(string? value, bool defaultValue = false)
        {
            if (bool.TryParse(value, out bool result))
                return result;

            return defaultValue;
        }

        public static string? LastCharacters(string str, int length)
        {
            if (str == null)
            {
                return null;
            }
            else if (str.Length >= length)
            {
                return str.Substring(str.Length - length, length);
            }
            else
            {
                return str;
            }
        }

        public static int WeekNumberInMonth(DateTime date)
        {
            DateTime beginningOfMonth = new DateTime(date.Year, date.Month, 1);

            while (date.Date.AddDays(1).DayOfWeek != CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek)
                date = date.AddDays(1);

            return (int)Math.Truncate((double)date.Subtract(beginningOfMonth).TotalDays / 7f) + 1;
        }

        public static string GetDateString(DateTime date)
        {
            // format = mmddyy
            string? year = FormatValue.LastCharacters(date.Year.ToString(), 2);
            string month = FormatValue.PadLeadingZero(date.Month.ToString(), 2);
            string day = FormatValue.PadLeadingZero(date.Day.ToString(), 2);

            return $"{month}{day}{year}";
        }

        public static string Date(DateTime? dateTime, string dateFormat = "MM/dd/yyyy")
        {
            if (dateTime == null)
            {
                return "";
            }

            return dateTime.Value.ToString(dateFormat);
        }

        public static string TimeOfDate(DateTime dateTime, string dateFormat = "hh:mm tt")
        {
            return dateTime.ToString(dateFormat);
        }

        public static DateTime ToDateTime(string date)
        {
            if (EmptyValue(date))
            {
                return DateTime.MinValue;
            }

            return System.DateTime.Parse(date);
        }

        public static string SortableDateTime(DateTime dateTime)
        {
            var isoDateTimeFormat = CultureInfo.InvariantCulture.DateTimeFormat;

            // "2013-10-10T22:10:00"
            return dateTime.ToString(isoDateTimeFormat.SortableDateTimePattern);
        }

        public static string LongDateTime(DateTime dateTime, string format = "")
        {
            string dateTimeFormat = "MM/dd/yyyy h:mm tt";

            if (NotEmptyValue(format))
            {
                dateTimeFormat = format;
            }

            return dateTime.ToString(dateTimeFormat);
        }

        public static string ShortDateTime(DateTime dateTime, string format = "")
        {
            string dateTimrFormat = "MM/dd/yyyy";

            if (NotEmptyValue(format))
            {
                dateTimrFormat = format;
            }

            return dateTime.ToString(format);
        }

        public static string Currency(decimal amount)
        {
            return string.Format("{0:C2}", amount);
        }

        public static string Currency(long amount)
        {
            // this is to support stripe amount - no decimal points...
            decimal convertedAmount = 0;
            if (amount > 0)
            {
                convertedAmount = amount / 100;
            }

            return string.Format("{0:C2}", convertedAmount);
        }

        public static string CurrencyNoDecimal(decimal amount)
        {
            return string.Format("{0:C0}", amount);
        }

        public static string TwoDecimalPoints(decimal amount)
        {
            return amount.ToString("0.00");
        }

        public static decimal TwoDigits(decimal amount)
        {
            return Math.Round(amount, 2);
        }

        public static string NewID()
        {
            return Guid.NewGuid().ToString();
        }

        public static string DeterministicGuid(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return NewID();

            using var md5 =
                System.Security.Cryptography.MD5.Create();

            byte[] hash =
                md5.ComputeHash(
                    System.Text.Encoding.UTF8.GetBytes(
                        input.Trim().ToLowerInvariant()));

            return new Guid(hash).ToString();
        }

        public static string RemoveQuote(string quotedString)
        {
            string unquotedString = "";

            if (FormatValue.NotEmptyValue(quotedString))
            {
                unquotedString = quotedString.Replace(@"""", "");
            }

            return unquotedString;
        }


        public static string OverLayText(this string SourceText, string OverLayText, int Index)
        {
            if (Index + OverLayText.Length > SourceText.Length)
            {
                throw ResponseStatusFactory.BadRequest("Out of bounds Exception...Check your Source text versus your overlay text versus your index.");
            }

            char[] arr1 = SourceText.ToCharArray();
            char[] arr2 = OverLayText.ToCharArray();
            Array.Copy(arr2, 0, arr1, Index, arr2.Length);
            return new string(arr1);
        }

        public static string Monthly(int month, int year)
        {
            return $"{month}{year}";
        }

        public static bool MinValue(DateTime dtTime)
        {
            return dtTime == DateTime.MinValue;
        }

        public static bool EmptyValue(string? attribute)
        {
            return string.IsNullOrWhiteSpace(attribute);
        }

        public static bool IsEqual(string? str1, string? str2, bool ignoreCase = true)
        {
            bool isEqual = false;

            if (string.Compare(str1, str2, ignoreCase) == 0)
            {
                isEqual = true;
            }

            return isEqual;
        }

        public static bool IsEqual(decimal dec11, decimal dec2)
        {
            return decimal.Equals(dec11, dec2);
        }

        public static bool IsEqual(DateTime date1, DateTime date2)
        {
            return DateTime.Equals(date1, date2);
        }

        public static bool NotEqual(string str1, string str2, bool ignoreCase = true)
        {
            return !IsEqual(str1, str2, ignoreCase);
        }

        public static bool NotEmptyValue(string? attribute)
        {
            return !EmptyValue(attribute);
        }

        public static bool IsNull(object? obj)
        {
            return obj is null;
        }

        public static bool NotNull(object? obj)
        {
            return obj is not null;
        }

        public static bool IsEmail(string email)
        {
            var r = new Regex(
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.Compiled,
                TimeSpan.FromMilliseconds(100)
            );

            return !string.IsNullOrEmpty(email) && r.IsMatch(email);
        }

        public static string InternationalPhoneNumber(string dialCode, string phoneNumber)
        {
            string internationalNumber = "";

            if (NotEmptyValue(dialCode))
            {

                // remove non numeric characters
                string formatted = Regex.Replace(phoneNumber, "[^0-9]", "");

                // prepend the dial code
                internationalNumber = $"{dialCode}{formatted}";
            }

            return internationalNumber;
        }

        public static bool ValidPhoneNumber(ref string phoneNumber, string dialCode)
        {
#if true
            phoneNumber = InternationalPhoneNumber(dialCode, phoneNumber);

            //INTERNATIONAL NUMBER -- UNCOMMENT WHEN WE LAUNCH INTERNATIONALLY
            var r = new Regex(@"^\+(?:[0-9]●?){6,14}[0-9]$");
            bool isPhone = NotEmptyValue(phoneNumber) && r.IsMatch(phoneNumber);
            return isPhone;
#else
            var r = new Regex(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$");
            bool isPhone = NotEmptyValue(phoneNumber) && r.IsMatch(phoneNumber);

            if (isPhone)
            {
                // format/standardize phone number to match cognito
                phoneNumber = r.Replace(phoneNumber, "+1$1$2$3");
            }

            return isPhone;
#endif
        }

        public static bool IsGUID(string guid)
        {
            var r = new Regex(@"^(\{{0,1}([0-9a-fA-F]){8}-([0-9a-fA-F]){4}-([0-9a-fA-F]){4}-([0-9a-fA-F]){4}-([0-9a-fA-F]){12}\}{0,1})$");
            return !String.IsNullOrEmpty(guid) && r.IsMatch(guid);
        }

        public static bool HasSpecialCharacter(string input)
        {
            string specialChar = @"\|!#$%&/()=?»«@£§€{}.-;'<>_,";
            foreach (var item in specialChar)
            {
                if (input.Contains(item)) return true;
            }

            return false;
        }

        public static bool IsValidPassword(string password)
        {
            const int MIN_LENGTH = 8;
            const int MAX_LENGTH = 15;

            if (password == null) throw ResponseStatusFactory.BadRequest("Please provide a password!");

            bool meetsLengthRequirements = password.Length >= MIN_LENGTH && password.Length <= MAX_LENGTH;
            bool hasSpecialCharacter = HasSpecialCharacter(password);

            bool hasUpperCaseLetter = false;
            bool hasLowerCaseLetter = false;
            bool hasDecimalDigit = false;

            if (meetsLengthRequirements)
            {
                foreach (char c in password)
                {
                    if (char.IsUpper(c)) hasUpperCaseLetter = true;
                    else if (char.IsLower(c)) hasLowerCaseLetter = true;
                    else if (char.IsDigit(c)) hasDecimalDigit = true;
                }
            }

            bool isValid = meetsLengthRequirements
                        && hasUpperCaseLetter
                        && hasLowerCaseLetter
                        && hasDecimalDigit
                        && hasSpecialCharacter;

            return isValid;
        }

        public static bool IsNumeric(string numericString)
        {
            bool isNumeric = false;

            if (NotEmptyValue(numericString))
            {
                isNumeric = Regex.IsMatch(numericString, @"^\d+$");
            }

            return isNumeric;
        }

        public static bool NotNumeric(string numericString)
        {
            return !IsNumeric(numericString);
        }

        public static string? GetString(Dictionary<string, object> htbl, string key)
        {
            string? value = "";

            if (htbl.ContainsKey(key))
            {
                if (NotNull(htbl[key]))
                {

                    value = htbl[key].ToString();
                }
            }

            return value;
        }

        public static T? GetObject<T>(Dictionary<string, object> htbl, string key)
        {
            T? value = default(T);

            if (htbl.ContainsKey(key))
            {
                if (NotNull(htbl[key]))
                {
                    object obj = htbl[key];
                    if (obj is T)
                    {
                        value = (T)obj;
                    }
                }
            }

            return value;
        }


        public static int GetInt(Dictionary<string, object> htbl, string key)
        {
            int value = int.MinValue;

            if (htbl.ContainsKey(key))
            {
                if (NotNull(htbl[key]))
                {

                    value = (int)htbl[key];
                }
            }

            return value;
        }

        public static double GetDouble(Dictionary<string, object> htbl, string key)
        {
            double value = double.MinValue;

            if (htbl.ContainsKey(key))
            {
                if (NotNull(htbl[key]))
                {

                    value = (double)htbl[key];
                }
            }

            return value;
        }

        public static string ReplaceContentToken(string content, Dictionary<string, object> keyValues)
        {
            // a token is wrapped with brackets. <[token_key]>
            string contentReplaced = content;

            foreach (string tokenKey in keyValues.Keys)
            {
                string? tokenValue = FormatValue.GetString(keyValues, tokenKey);
                contentReplaced = contentReplaced.Replace(tokenKey, tokenValue);
            }

            return contentReplaced;
        }


        public static int ToInt(string stringValue, int defaultValue = 0)
        {
            if (FormatValue.EmptyValue(stringValue))
            {
                return defaultValue;
            }

            int convertedInt = defaultValue;
            if (!int.TryParse(stringValue, out convertedInt))
            {
                return defaultValue;
            }

            return convertedInt;
        }

        public static long ToLong(string stringValue, long defaultValue = 0)
        {
            if (FormatValue.EmptyValue(stringValue))
            {
                return defaultValue;
            }

            long convertedLong = defaultValue;
            if (!long.TryParse(stringValue, out convertedLong))
            {
                return defaultValue;
            }

            return convertedLong;
        }

        public static decimal ToDecimal(string stringValue, decimal defaultValue = 0)
        {
            if (FormatValue.EmptyValue(stringValue))
            {
                return defaultValue;
            }

            decimal convertedDecimal = defaultValue;
            if (!decimal.TryParse(stringValue, out convertedDecimal))
            {
                return defaultValue;
            }

            return convertedDecimal;
        }

        public static string Replace(string sourceString, char sourceChar, char replaceChar)
        {
            String replaceString = sourceString;
            return replaceString.Replace(sourceChar, replaceChar);
        }

        public static byte[]? ObjectToByteArray(object obj)
        {
            if (obj == null)
                return null;

            return JsonSerializer.SerializeToUtf8Bytes(obj, obj.GetType());
        }

        public static object? ByteArrayToObject(byte[] arrBytes, Type type)
        {
            if (arrBytes == null || type == null)
                return null;
            return JsonSerializer.Deserialize(arrBytes, type);
        }

        // Optionally, you can add a generic version for convenience
        public static T? ByteArrayToObject<T>(byte[] arrBytes)
        {
            if (arrBytes == null)
                return default(T);
            return JsonSerializer.Deserialize<T>(arrBytes);
        }

        public static Tuple<int, int, int> HexToRGB(string hexString)
        {
            //replace # occurences
            if (hexString.IndexOf('#') != -1)
                hexString = hexString.Replace("#", "");

            int r, g, b = 0;

            r = int.Parse(hexString.Substring(0, 2), NumberStyles.AllowHexSpecifier);
            g = int.Parse(hexString.Substring(2, 2), NumberStyles.AllowHexSpecifier);
            b = int.Parse(hexString.Substring(4, 2), NumberStyles.AllowHexSpecifier);

            return new Tuple<int, int, int>(r, g, b);
        }

        public static string RGBToHex(int r, int g, int b)
        {
            return $"#{r:X2}{g:X2}{b:X2}";
        }

#if false
        public static string HexConverter(Color c)
        {
            return string.Format("#{0:X6}", c.ToArgb() & 0x00FFFFFF);
        }
#endif

        // item1 = mm, item2=dd, item3=yyyy
        private static Tuple<string, string, string> ParseTransactDate(DateTime dtTransact)
        {
            string year = FormatValue.PadLeadingZero(dtTransact.Year.ToString(), 4);
            string month = FormatValue.PadLeadingZero(dtTransact.Month.ToString(), 2);
            string day = FormatValue.PadLeadingZero(dtTransact.Day.ToString(), 2);

            return new Tuple<string, string, string>(month, day, year);
        }

        public static string GetTransactDate(DateTime dtTransact)
        {
            Tuple<string, string, string> parsedDate = ParseTransactDate(dtTransact);
            return $"{parsedDate.Item1}{parsedDate.Item2}{parsedDate.Item3}";
        }

        public static string GetTransactMonthYear(DateTime dtTransact)
        {
            Tuple<string, string, string> parsedDate = ParseTransactDate(dtTransact);
            return $"{parsedDate.Item1}{parsedDate.Item3}";
        }

        public static string GetTransactYear(DateTime dtTransact)
        {
            Tuple<string, string, string> parsedDate = ParseTransactDate(dtTransact);
            return $"{parsedDate.Item3}";
        }

        public static Tuple<int, int>? ParseTransactMonthYear(string monthYear)
        {
            Tuple<int, int>? parsedValues = null;

            if (FormatValue.NotEmptyValue(monthYear))
            {
                string month = monthYear.Substring(0, 2);
                string year = monthYear.Substring(2);

                parsedValues = new Tuple<int, int>(int.Parse(month), int.Parse(year));
            }

            return parsedValues;
        }

        public static Tuple<int, int, int>? ParseTransactDate(string date)
        {
            Tuple<int, int, int>? parsedValues = null;

            if (FormatValue.NotEmptyValue(date))
            {
                string month = date.Substring(0, 2);
                string day = date.Substring(2, 2);
                string year = date.Substring(4);

                parsedValues = new Tuple<int, int, int>(int.Parse(month), int.Parse(day), int.Parse(year));
            }

            return parsedValues;
        }

        public static List<T> CreateList<T>(
            int capacity)
        {
            List<T> list = new(capacity);

            for (int i = 0; i < capacity; i++)
            {
                list.Add(default!);
            }

            return list;
        }

        public static int GetWeekNumberOfMonth(DateTime date)
        {
#if false
            date = date.Date;
            DateTime firstMonthDay = new DateTime(date.Year, date.Month, 1);
            DateTime firstMonthMonday = firstMonthDay.AddDays((DayOfWeek.Monday + 7 - firstMonthDay.DayOfWeek) % 7);
            if (firstMonthMonday > date)
            {
                firstMonthDay = firstMonthDay.AddMonths(-1);
                firstMonthMonday = firstMonthDay.AddDays((DayOfWeek.Monday + 7 - firstMonthDay.DayOfWeek) % 7);
            }
            return (date - firstMonthMonday).Days / 7 + 1;
#else
            DateTime beginningOfMonth = new DateTime(date.Year, date.Month, 1);

            while (date.Date.AddDays(1).DayOfWeek != CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek)
                date = date.AddDays(1);

            return (int)Math.Truncate((double)date.Subtract(beginningOfMonth).TotalDays / 7f) + 1;
#endif
        }

        public static DateTime GetLocalTime(
            double longitude,
            double latitude,
            DateTime utcTime)
        {
            string tzIana =
                GetTimeZone(
                    latitude,
                    longitude);

            if (string.IsNullOrWhiteSpace(tzIana))
            {
                return utcTime;
            }

            string timeZoneId =
                RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                    ? TZConvert.IanaToWindows(tzIana)
                    : tzIana;

            TimeZoneInfo timeZoneInfo =
                TimeZoneInfo.FindSystemTimeZoneById(
                    timeZoneId);

            DateTime normalizedUtcTime =
                utcTime.Kind == DateTimeKind.Utc
                    ? utcTime
                    : DateTime.SpecifyKind(
                        utcTime,
                        DateTimeKind.Utc);

            return TimeZoneInfo.ConvertTimeFromUtc(
                normalizedUtcTime,
                timeZoneInfo);
        }

        public static DateTime GetLocalTime(string timeZone, DateTime utcTime)
        {
            TimeZoneInfo? timeZoneInfo = null;
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                var tzMs = TZConvert.IanaToWindows(timeZone);
                timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(tzMs);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
            }

            var tzInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
            return TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzInfo);
        }

        public static string GetTimeZone(double longitude, double latitude)
        {
            return TimeZoneLookup.GetTimeZone(latitude, longitude).Result;

        }

        public static bool SameDate(DateTime dt1, DateTime dt2)
        {
            return (dt1.Date == dt2.Date);
        }

        public static string GetFileExtension(string filePath)
        {
            string fileExtension = "";

            // Find the last occurrence of the period character in the file path
            int lastPeriodIndex = filePath.LastIndexOf('.');

            // If a period was found, extract the file extension
            if (lastPeriodIndex != -1)
            {
                fileExtension = filePath.Substring(lastPeriodIndex + 1);
            }

            return fileExtension;
        }

        public static string FixLength(string stringToFix, int size = 1024)
        {
            string fixLength = stringToFix;

            if (stringToFix.Length > size)
            {
                fixLength = fixLength.Substring(0, size);
            }

            return fixLength;
        }

        public static string GenerateOrderNumber(string prefix = "")
        {
            // Generate a timestamp-based unique identifier
            string uniqueId = Guid.NewGuid().ToString("N").Substring(0, 8);

            // Combine prefix, timestamp, and unique identifier to form the order number
            return prefix + DateTime.UtcNow.ToString("yyyyMMddHHmmss") + uniqueId;
        }

        public static int MonthsBetween(DateTime startDate, DateTime endDate)
        {
            int monthsApart = (endDate.Year - startDate.Year) * 12 + endDate.Month - startDate.Month;

            // Adjust if endDate's day is less than startDate's day
            if (endDate.Day < startDate.Day)
            {
                monthsApart--;
            }

            return monthsApart;
        }

        private static long GetRandomNumber(RandomNumberGenerator rng, long maxExclusive)
        {
            byte[] randomNumber = new byte[4];
            rng.GetBytes(randomNumber);
            return BitConverter.ToUInt32(randomNumber, 0) % maxExclusive;
        }

        public static string GenerateAlphaNumericCode(int length = 7)
        {
            string characters = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            using (var rng = RandomNumberGenerator.Create())
            {
                return new string(Enumerable.Range(0, length)
                    .Select(_ => characters[(int)GetRandomNumber(rng, characters.Length)])
                    .ToArray());
            }
        }

        // support for tiny url
        public static string GenerateTinyUrlCode(long seed, int length = 9)
        {
            // Define characters for the ticket number
            string characters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            using (var rng = RandomNumberGenerator.Create())
            {
                return new string(Enumerable.Range(0, length)
                    .Select(_ => characters[(int)GetRandomNumber(rng, characters.Length)])
                    .ToArray());
            }
        }

        public static string FixedString(string originalString, int numberOfChars, string endChars = "...")
        {
            string fixedString = originalString;

            if (originalString.Length >= numberOfChars)
            {
                fixedString = originalString.Substring(0, numberOfChars);

                StringBuilder stringBuilder = new StringBuilder(fixedString);
                stringBuilder.Remove(fixedString.Length - endChars.Length, endChars.Length);
                stringBuilder.Insert(fixedString.Length - endChars.Length, endChars);
                fixedString = stringBuilder.ToString();
            }

            return fixedString;
        }

        public static string FormattedEIN(string ein)
        {
            // does it have a - already?
            if (ein.Contains('-'))
            {
                ein = ein.Replace("-", "");
            }

            if (FormatValue.NotNumeric(ein) || (ein.Length != 9))
            {
                throw ResponseStatusFactory.BadRequest("Invalid EIN provided.");
            }

            string formattedEIN = ein.Substring(0, 2) + "-" + ein.Substring(2);
            return formattedEIN;
        }

        public static string GetYearMonth()
        {
            return DateTime.UtcNow.ToString("yyyy-MM");
        }

        public static string GetYearMonth(DateTime dtTime)
        {
            return dtTime.ToString("yyyy-MM");
        }

        public static string GetYear(DateTime dtTime)
        {
            return dtTime.ToString("yyyy");
        }

        public static DateTime YearMonthToDateTime(string yearMonth)
        {
            DateTime dt = DateTime.ParseExact(yearMonth, "yyyy-MM", CultureInfo.InvariantCulture);
            if (DateUndefined(dt))
            {
                dt = DateTime.MinValue;
            }

            return dt;
        }

        public static DateTime GetThanksgiving(int year)
        {
            // Thanksgiving in the United States falls on the fourth Thursday of November.
            DateTime thanksgiving = new DateTime(year, 11, 1);
            int daysUntilThursday = ((int)DayOfWeek.Thursday - (int)thanksgiving.DayOfWeek + 7) % 7;
            thanksgiving = thanksgiving.AddDays(daysUntilThursday + 21);

            return thanksgiving;
        }

        public static string GenerateCaseNumber(string prefix = "")
        {
            // Get current date and time
            DateTime now = DateTime.Now;

            // Generate a random number between 100 and 999
            Random random = new Random(DateTime.Now.Millisecond);
            int randomNumber = random.Next(100, 1000);

            // Format the current date and time (shortened)
            string timestamp = now.ToString("yyMMddHHmm");

            // Generate a random letter
            char randomLetter = (char)random.Next('A', 'Z' + 1);

            // Combine all components to create the case number
            string caseNumber = $"{randomLetter}{timestamp}-{randomNumber}";

            if (NotEmptyValue(prefix))
            {
                caseNumber = $"{prefix.ToUpper()}-{randomLetter}{timestamp}-{randomNumber}";
            }

            return caseNumber;
        }

        public static string AppendQueryString(string url, string queryString)
        {
            string appendedUrl = "";

            // Check if the original URL already contains a query string
            if (url.Contains("?"))
            {
                // Append the new query string using the '&' delimiter
                appendedUrl = $"{url}&{queryString}";
            }
            else
            {
                // Append the new query string using the '?' delimiter
                appendedUrl = $"{url}?{queryString}";
            }

            return appendedUrl;
        }

        // 3rd wednesday of the month -> DayOfWeek.Wednesday and n=3
        public static DateTime GetNthWeekdayOfMonth(int year, int month, DayOfWeek dayOfWeek, int n)
        {
            // Get the first day of the month
            DateTime firstDayOfMonth = new DateTime(year, month, 1);

            // Find the first occurrence of the specified day of the week in the month
            DateTime date = firstDayOfMonth.AddDays((dayOfWeek - firstDayOfMonth.DayOfWeek + 7) % 7);

            // Add (n - 1) weeks to get to the nth occurrence
            date = date.AddDays(7 * (n - 1));

            // Check if the resulting date is still within the same month
            if (date.Month != month)
            {
                throw ResponseStatusFactory.BadRequest("There are less than " + n + " " + dayOfWeek + "s in this month.");
            }

            return date;
        }

        public static DayOfWeekAndWeekNumber GetDayOfWeekAndWeekNumber(DateTime date)
        {
            // Calculate the week number within the month
            int weekNumber = (date.Day - 1) / 7 + 1;

            // Determine the day of the week
            DayOfWeek dayOfWeek = date.DayOfWeek;

            // Return a custom structure containing both the day of the week and week number
            return new DayOfWeekAndWeekNumber(dayOfWeek, weekNumber);
        }

        public static string RemoveNonNumericCharacters(string input)
        {
            return Regex.Replace(input, @"\D", "");
        }

        public static DateTime GetNextWeekday(DateTime currentDate, DayOfWeek day)
        {
            // Calculate days until the next occurrence of the target day
            int daysToAdd = ((int)day - (int)currentDate.DayOfWeek + 7) % 7;
            if (daysToAdd == 0)
            {
                daysToAdd = 7; // Ensure the next occurrence is in the future, not today
            }

            return currentDate.AddDays(daysToAdd);
        }

        public static string InsertAtPosition(string original, string toInsert, int position)
        {
            if (original == null || toInsert == null)
            {
                throw ResponseStatusFactory.BadRequest("String arguments cannot be null.");
            }
            if (position < 0 || position > original.Length)
            {
                throw ResponseStatusFactory.BadRequest("Position must be within the bounds of the original string.");
            }

            string result = original.Substring(0, position) + toInsert + original.Substring(position);
            return result;
        }

        public static Tuple<string, string> SplitName(string fullName)
        {
            string[] nameParts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            string firstName;
            string lastName;

            if (nameParts.Length == 1)
            {
                firstName = nameParts[0];
                lastName = ""; // or you can set a default value or handle it differently
            }
            else if (nameParts.Length >= 2)
            {
                firstName = nameParts[0];
                lastName = string.Join(" ", nameParts.Skip(1));
            }
            else
            {
                firstName = "";
                lastName = "";
            }

            return new Tuple<string, string>(firstName, lastName);
        }
        public static string GetUpToNumberOfCharacters(string input, int numberOfCharacters)
        {
            if (string.IsNullOrEmpty(input))
            {
                throw ResponseStatusFactory.BadRequest("Input string cannot be null or empty");
            }

            string upToNumberOfCharacters = input.Length <= numberOfCharacters ? input : input.Substring(0, numberOfCharacters);
            return upToNumberOfCharacters.Trim();
        }

        public static string GetLocalPart(string emailAddress)
        {
            string localPart = "";

            // Split the email address based on '@'
            string[] parts = emailAddress.Split('@');

            // Check if there are two parts (username and domain)
            if (parts.Length == 2)
            {
                // Get the first part (username)
                localPart = parts[0];
            }

            return localPart;
        }

        public static string RemoveInternationalPrefix(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return string.Empty;

            phoneNumber = phoneNumber.Trim();

            // Normalize common formatting noise
            phoneNumber = phoneNumber.Replace(" ", "")
                                     .Replace("-", "")
                                     .Replace("(", "")
                                     .Replace(")", "");

            // Handle leading +
            if (phoneNumber.StartsWith("+"))
            {
                // US country code
                if (phoneNumber.StartsWith("+1"))
                {
                    return phoneNumber.Substring(2);
                }

                // Generic: strip '+' and return remaining number
                return phoneNumber.Substring(1);
            }

            // Handle 00 international prefix (common in EU)
            if (phoneNumber.StartsWith("00"))
            {
                return phoneNumber.Substring(2);
            }

            return phoneNumber;
        }

        public static string CapitalizeFirstLetter(string word)
        {
            if (string.IsNullOrEmpty(word))
            {
                return word; // Return the original string if it's null or empty
            }

            return char.ToUpper(word[0]) + word.Substring(1).ToLower().Trim();
        }

        public static string RemoveEmptySpaces(string word)
        {
            if (string.IsNullOrEmpty(word))
            {
                return word; // Return the original string if it's null or empty
            }

            return word.Replace(" ", ""); ;
        }

        public static string EscapeDoubleQuotes(string input)
        {
            // Replace all double quotes with escaped double quotes
            return input.Replace("\"", "\\\"");
        }

        public static bool IsDarkColor(string hexColor)
        {
            Color color = HexToColor(hexColor);

            // Normalize the RGB components
            double r = color.R / 255.0;
            double g = color.G / 255.0;
            double b = color.B / 255.0;

            // Calculate luminance
            double luminance = 0.2126 * r + 0.7152 * g + 0.0722 * b;

            // Decide if the luminance is lower than the threshold for "dark"
            // A threshold of 0.5 means 128 on a 0-255 scale (128/255 = 0.5)
            return luminance < 0.5;
        }

        public static Color HexToColor(string hex)
        {
            // Remove the '#' if it is there
            if (hex.StartsWith("#"))
            {
                hex = hex.Substring(1);
            }

            // Parse the hex string into RGB components
            int r = int.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
            int g = int.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
            int b = int.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);

            // Return the Color object
            return Color.FromArgb(r, g, b);
        }

        public static int RandomNumber(int minValue, int maxValue)
        {
            // random object with the specified seed
            Random random = new Random(DateTime.Now.Millisecond);

            // Generate a random number between minValue and maxValue
            return random.Next(minValue, maxValue);
        }

        public static bool IsGuid(string input)
        {
            return Guid.TryParse(input, out _);
        }

        public static bool IsSlug(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return Regex.IsMatch(value, "^[a-z0-9]+(?:-[a-z0-9]+)*$");
        }

        public static DateTime ConvertUtcToLocal(DateTime utcTime, string ianaTimeZone)
        {
            DateTimeZone zone = DateTimeZoneProviders.Tzdb[ianaTimeZone];
            Instant instant = Instant.FromDateTimeUtc(utcTime);
            ZonedDateTime zonedTime = instant.InZone(zone);
            return zonedTime.ToDateTimeUnspecified();
        }

        public static string EncodeUrl(string url)
        {
            string encodedUrl = url;
            if (FormatValue.NotEmptyValue(url))
            {
                encodedUrl = WebUtility.UrlEncode(url);
            }

            return encodedUrl;
        }

        public static string TinyUrl(string shortCode)
        {
            return $"https://tinyurl.gogiveanywhere.com/{shortCode}";
        }

        public static string RaffleUrl(string organizationID, string eventID, ILambdaContext context, bool isEmbeddedMode = false)
        {
            string url = "";

            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/raffle/{eventID}?organizationid={organizationID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/raffle/{eventID}?organizationid={organizationID}";
            }

            return isEmbeddedMode ? $"{url}&embedded=1" : url;
        }

        public static string AuctionUrl(string organizationID, string eventID, ILambdaContext context, bool isEmbeddedMode = false)
        {
            string url = "";

            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/auction/{eventID}?organizationid={organizationID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/auction/{eventID}?organizationid={organizationID}";
            }

            return isEmbeddedMode ? $"{url}&embedded=1" : url;
        }

        public static string EventUrl(string organizationID, string eventID, ILambdaContext context, bool isEmbeddedMode = false)
        {
            string url = "";

            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/event/{eventID}?organizationid={organizationID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/event/{eventID}?organizationid={organizationID}";
            }

            return isEmbeddedMode ? $"{url}&embedded=1" : url;
        }


        public static string StoreUrl(string organizationID, string storeID, ILambdaContext context, bool isEmbeddedMode = false)
        {
            string url = "";

            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/shop/{storeID}?organizationid={organizationID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/shop/{storeID}?organizationid={organizationID}";
            }

            return isEmbeddedMode ? $"{url}&embedded=1" : url;
        }

        public static string ClassUrl(string organizationID, string classID, ILambdaContext context, bool isEmbeddedMode = false)
        {
            string url = "";

            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/class/{classID}?organizationid={organizationID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/class/{classID}?organizationid={organizationID}";
            }

            return isEmbeddedMode ? $"{url}&embedded=1" : url;
        }

        /// <summary>
        /// GIVE-2980: link that lets a class registrant complete an unpaid
        /// order. The white site's classsignup page loads the order from the
        /// path and the organization from the query string.
        /// </summary>
        public static string ClassSignupUrl(string organizationID, string orderID, ILambdaContext context, string qrcodeID = "")
        {
            string url = "";

            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/class/classsignup/{orderID}?organizationid={organizationID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/class/classsignup/{orderID}?organizationid={organizationID}";
            }

            if (FormatValue.NotEmptyValue(qrcodeID))
            {
                url = $"{url}&qrcode_id={qrcodeID}";
            }

            return url;
        }

        public static string CampaignUrl(string organizationID, string campaignID, ILambdaContext context, bool isEmbeddedMode = false)
        {
            string url = "";

            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/campaign?qrcode_id={campaignID}&organizationid={organizationID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/campaign?qrcode_id={campaignID}&organizationid={organizationID}";
            }

            return isEmbeddedMode ? $"{url}&embedded=1" : url;
        }

        public static string ContactListUrl(string organizationID, ILambdaContext context, bool isEmbeddedMode = false)
        {

            string url = "";
            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/contact?organizationid={organizationID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/contact?organizationid={organizationID}";
            }

            return isEmbeddedMode ? $"{url}&embedded=1" : url;
        }

        public static string TeamUrl(string organizationID, string campaignID, string teamID, string teamMemberID, ILambdaContext context)
        {
            string url = "";

            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/team?teamid={teamID}&memberid={teamMemberID}&organizationid={organizationID}&qrcode_id={campaignID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/team?teamid={teamID}&memberid={teamMemberID}&organizationid={organizationID}&qrcode_id={campaignID}";
            }

            return url;
        }

        public static string SponsoredTeamUrl(string sponsorAccountID, string sponsorUsername, string organizationID, string campaignID, string teamID, string teamMemberID, ILambdaContext context)
        {
            string url = "";
            string runway = AWSBaseClass.GetAlias(context);

            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/team?teamid={teamID}&memberid={teamMemberID}&username={sponsorUsername}&sponsorAccountid={sponsorAccountID}&organizationid={organizationID}&qrcode_id={campaignID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/team?teamid={teamID}&memberid={teamMemberID}&username={sponsorUsername}&sponsorAccountid={sponsorAccountID}&organizationid={organizationID}&qrcode_id={campaignID}";
            }

            return url;
        }


        public static string ManageTeamUrl(string teamID, string campaignID, ILambdaContext context)
        {
            string url = "";

            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://gogiveanywhere.com/team/captain/{teamID}/{campaignID}";
            }
            else
            {
                url = $"https://stage.gogiveanywhere.com/team/captain/{teamID}/{campaignID}";
            }

            return url;
        }

        public static string TeamMemberUrl(string organizationID, string campaignID, string teamID, string memberID, ILambdaContext context)
        {
            string url = "";

            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/team?teamid={teamID}&organizationid={organizationID}&qrcode_id={campaignID}&memberid={memberID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/team?teamid={teamID}&organizationid={organizationID}&qrcode_id={campaignID}&memberid={memberID}";
            }

            return url;
        }

        public static string SponsorshipUrl(string individualAccountID, ILambdaContext context)
        {
            string url = "";

            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/sponsorship/{individualAccountID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/sponsorship/{individualAccountID}";
            }

            return url;
        }


        public static string CancelScheduleGivingUrl(string schedulePaymentID, string pledgePaymentID, ILambdaContext context)
        {
            string url = "";
            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://gogiveanywhere.com/schedulegiving?schedulepaymentid={schedulePaymentID}&pledgepaymentid={pledgePaymentID}";
            }
            else
            {
                url = $"https://stage.gogiveanywhere.com/schedulepayment?schedulepaymentid={schedulePaymentID}&pledgepaymentid={pledgePaymentID}";
            }

            return url;
        }


        public static string SpotlightUrl(string spotlightID, string organizationID, ILambdaContext context)
        {
            string url = "";
            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/spotlight?spotlightid={spotlightID}&organizationid={organizationID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/spotlight?spotlightid={spotlightID}&organizationid={organizationID}";
            }

            return url;
        }

        public static string ReferralUrl(string accountID, string accountTypeID, string programID, string referralCode, ILambdaContext context)
        {
            string url = "";
            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/referral?{accountTypeID}={accountID}&referral_code={referralCode}&programid={programID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/referral?{accountTypeID}={accountID}&referral_code={referralCode}&programid={programID}";
            }

            return url;
        }

        public static string SponsorUrl(string organizationID, string campaignID, ILambdaContext context)
        {

            string url = "";
            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://gogiveanywhere.com/sponsor/{organizationID}/{campaignID}";
            }
            else
            {
                url = $"https://stage.gogiveanywhere.com/sponsor/{organizationID}/{campaignID}";
            }

            return url;
        }

        public static string SponsoredCampaignUrl(string individualID, string campaignID, ILambdaContext context)
        {

            string url = "";
            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/individual/sponsor?individualid={individualID}&campaignid={campaignID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/individual/sponsor?individualid={individualID}&campaignid={campaignID}";
            }

            return url;
        }

        public static string IndividualSponsorUrl(string individualID, ILambdaContext context)
        {

            string url = "";
            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://campaign.gogiveanywhere.com/individual/sponsor?individualid={individualID}";
            }
            else
            {
                url = $"https://stage.campaign.gogiveanywhere.com/individual/sponsor?individualid={individualID}";
            }

            return url;
        }

        public static string LogInUrl(ILambdaContext context)
        {

            string url = "https://stage.gogiveanywhere.com/auth/login";
            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://gogiveanywhere.com/auth/login";
            }

            return url;
        }

        public static string AcceptCommunityUrl(string communityOwnerID, string communityID, string memberID, ILambdaContext context)
        {

            string url = "https://stage.gogiveanywhere.com/community/accept";
            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://gogiveanywhere.com/community/accept";
            }

            url += $"?communityownerid={communityOwnerID}&communityid={communityID}&memberid={memberID}";
            return url;
        }

        public static string AcceptTeamUrl(string campaignID, string teamID, string email, ILambdaContext context)
        {

            string url = "https://stage.gogiveanywhere.com/team/member/invite";
            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://gogiveanywhere.com/team/member/invite";
            }

            url += $"?teamid={teamID}&campaignid={campaignID}&email={email}";
            return url;
        }


        public static string AcceptCaptainUrl(string teamID, string email, string name, ILambdaContext context)
        {

            string endpointRunway = "dev";
            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                endpointRunway = "prod";
            }

            return $"https://6op50ujgu6.execute-api.us-east-1.amazonaws.com/{endpointRunway}/campaign/team/captain/accept?teamid={teamID}&email={email}&name={name}";
        }

        public static string SignupTeamUrl(string teamID, ILambdaContext context)
        {

            string url = "https://stage.gogiveanywhere.com/signup";
            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://gogiveanywhere.com/signup";
            }

            url += $"?teamid={teamID}";
            return url;
        }

        public static string SignupCommunityUrl(string communityID, ILambdaContext context)
        {

            string url = "https://stage.gogiveanywhere.com/pricing";
            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://gogiveanywhere.com/pricing";
            }
            url += $"?communityid={communityID}";
            return url;
        }

        // this function remove all non numeric characters from the input string
        public static string NumericString(string alphanumeric)
        {
            string digits = "";
            if (FormatValue.NotEmptyValue(alphanumeric))
            {
                // Use LINQ to filter out non-digit characters
                digits = new string(alphanumeric
                    .Where(char.IsDigit)
                    .ToArray());
            }

            return digits;
        }

        public static string GetRunwayUrl(string Url, ILambdaContext context)
        {
            string runwayUrl = Url;

            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) != RunwayType.Type.Prod)
            {
                // Split the original URL into parts
                string[] parts = Url.Split(new string[] { "://" }, StringSplitOptions.None);

                if (parts.Length == 2)
                {
                    string scheme = parts[0];
                    string[] hostAndPath = parts[1].Split(new char[] { '/' }, 2);
                    string host = hostAndPath[0];
                    string path = "/" + hostAndPath[1];

                    // Reconstruct the URL with the subdomain
                    runwayUrl = $"{scheme}://stage.{host}{path}";
                }
            }

            return runwayUrl;
        }

        public static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        public static string PickupScheduleUrl(string organizationID, string classID, string sessionID, ILambdaContext context)
        {
            string url = "";

            string runway = AWSBaseClass.GetAlias(context);
            if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
            {
                url = $"https://gogiveanywhere.com/class/scheduled-pickups/{organizationID}/{classID}/{sessionID}";
            }
            else
            {
                url = $"https://stage.gogiveanywhere.com/class/scheduled-pickups/{organizationID}/{classID}/{sessionID}";
            }

            return url;
        }

        public static long ConvertToCents(decimal amount)
        {
            long cents = decimal.ToInt64(Math.Round(amount * 100m, 0, MidpointRounding.AwayFromZero));
            return cents;
        }

        public static DateTime? DateFromFormattedString(string formattedString)
        {
            DateTime? dt = null;

            if (FormatValue.NotEmptyValue(formattedString))
            {
                if (FormatValue.NotEqual(formattedString.ToLower().Trim(), "none"))
                {
                    dt = FormatValue.ToDateTime(formattedString);
                }
            }

            return dt;
        }

        public static string Slugify(string name)
        {
            return Slug.Create(name);
        }

        public static string GetCode(string prefix, int length = 7)
        {
            return $"{prefix}-{GenerateAlphaNumericCode(length)}";
        }

        // normalize a string to a standard format - to support query for campaign, 
        // event, store, ..., etc
        public static string NormalizeNameForQuery(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "";

            value = value.Trim().ToLowerInvariant();
            value = value.Replace("-", " ");
            value = value.Replace("_", " ");

            while (value.Contains("  "))
                value = value.Replace("  ", " ");

            return value;
        }

        public static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }

        public static string StripExtension(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            try
            {
                // Normalize
                string value = input.Trim();

                // Remove query string or fragment
                int queryIndex = value.IndexOfAny(new[] { '?', '#' });
                if (queryIndex >= 0)
                    value = value.Substring(0, queryIndex);

                // Extract just the filename if path is included
                value = System.IO.Path.GetFileName(value);

                if (string.IsNullOrEmpty(value))
                    return string.Empty;

                // Handle cases like ".html" (no filename, only extension)
                if (value.StartsWith('.') && value.Count(c => c == '.') == 1)
                    return string.Empty;

                // Use Path API for reliability
                string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(value);

                return fileNameWithoutExtension ?? string.Empty;
            }
            catch
            {
                // Fail-safe: never throw
                return string.Empty;
            }
        }

        public static string GetLightColor(string hexColor, double amount = 0.9)
        {
            if (string.IsNullOrWhiteSpace(hexColor))
                return "#F5F5F5";

            hexColor = hexColor.Replace("#", "");

            if (hexColor.Length != 6)
                return "#F5F5F5";

            int r = Convert.ToInt32(hexColor.Substring(0, 2), 16);
            int g = Convert.ToInt32(hexColor.Substring(2, 2), 16);
            int b = Convert.ToInt32(hexColor.Substring(4, 2), 16);

            // Blend with white (255,255,255)
            r = (int)(r + (255 - r) * amount);
            g = (int)(g + (255 - g) * amount);
            b = (int)(b + (255 - b) * amount);

            return $"#{r:X2}{g:X2}{b:X2}";
        }

        public static bool IsJson(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            input = input.Trim();

            try
            {
                JToken.Parse(input);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool QueryMatch(
            string query,
            params string[] values)
        {
            if (string.IsNullOrWhiteSpace(query))
                return true;

            var q = Slugify(query);

            return values.Any(v =>
                Slugify(v ?? "")
                    .Contains(q));
        }

        public static bool DateUndefined(DateTime? date)
        {
            return !date.HasValue || date.Value == DateTime.MinValue;
        }

        public static bool DateDefined(DateTime? date)
        {
            return !DateUndefined(date);
        }

        public static string TruncateText(
            string text,
            int maxLength = 1000)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            if (maxLength <= 3)
                return text.Substring(0, maxLength);

            return text.Length <= maxLength
                ? text
                : text.Substring(0, maxLength - 3) + "...";
        }

        public static bool HasQueryParameters(string url)
        {
            return !string.IsNullOrEmpty(new Uri(url).Query);
        }

        public static async Task<bool> UrlFileExistsAsync(string url, string? expectedContentType = null)
        {
            // pdf - "application/pdf", jpg - "image/jpeg", png - "image/png", gif - "image/gif", txt - "text/plain", csv - "text/csv"
            return await UrlFile.FileExistsAsync(url, expectedContentType);
        }

    }
}
