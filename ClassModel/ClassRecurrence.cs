using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ScanPay.Class.Model
{
    public static class ClassRecurrence
    {
        // Convert scheduling intent at the Class domain boundary. Callers never assemble iCal.
        public static string BuildRule(string frequency, int interval, IEnumerable<string> daysOfWeek,
            int? occurrenceCount, DateTime? untilUtc, int? dayOfMonth, int? weekOfMonth)
        {
            if (occurrenceCount.HasValue && untilUtc.HasValue)
                throw new InvalidOperationException("Choose a number of sessions or an end date, not both.");
            if (untilUtc.HasValue && untilUtc.Value.Kind != DateTimeKind.Utc)
                throw new InvalidOperationException("Convert the recurrence end to UTC using the class time zone.");
            if (dayOfMonth.HasValue && (dayOfMonth.Value == 0 || Math.Abs(dayOfMonth.Value) > 31))
                throw new InvalidOperationException("Choose a valid day of month.");
            if (weekOfMonth.HasValue && (weekOfMonth.Value == 0 || Math.Abs(weekOfMonth.Value) > 5))
                throw new InvalidOperationException("Choose a valid week of month.");
            var days = daysOfWeek.Select(day => day.Trim().ToUpperInvariant()).Distinct().ToArray();
            if (days.Any(day => !new[] { "MO", "TU", "WE", "TH", "FR", "SA", "SU" }.Contains(day)))
                throw new InvalidOperationException("Choose valid weekdays.");
            var parts = new List<string> { "FREQ=" + frequency.ToUpperInvariant(), "INTERVAL=" + interval };
            if (days.Length > 0) parts.Add("BYDAY=" + string.Join(",", days));
            if (dayOfMonth.HasValue) parts.Add("BYMONTHDAY=" + dayOfMonth.Value);
            if (weekOfMonth.HasValue) parts.Add("BYSETPOS=" + weekOfMonth.Value);
            if (occurrenceCount.HasValue) parts.Add("COUNT=" + occurrenceCount.Value);
            if (untilUtc.HasValue) parts.Add("UNTIL=" + untilUtc.Value.ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture));
            return ValidateRule(string.Join(";", parts));
        }

        public static string ValidateRule(string value)
        {
            string rule = value.Trim().ToUpperInvariant();
            if (rule.StartsWith("RRULE:")) rule = rule.Substring(6);
            var parts = new Dictionary<string, string>();
            foreach (string part in rule.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                var pair = part.Split('=');
                if (pair.Length != 2 || !parts.TryAdd(pair[0], pair[1]))
                    throw new InvalidOperationException("Invalid or duplicated recurrence rule part.");
            }
            if (!parts.TryGetValue("FREQ", out var frequency) || frequency is not ("DAILY" or "WEEKLY" or "MONTHLY" or "YEARLY"))
                throw new InvalidOperationException("Choose daily, weekly, monthly or yearly recurrence.");
            var allowed = new[] { "FREQ", "INTERVAL", "BYDAY", "BYMONTHDAY", "BYMONTH", "BYSETPOS", "WKST", "COUNT", "UNTIL" };
            if (parts.Keys.Any(key => !allowed.Contains(key))) throw new InvalidOperationException("Unsupported recurrence rule part.");
            foreach (string key in new[] { "INTERVAL", "COUNT" })
                if (parts.TryGetValue(key, out var number) && (!int.TryParse(number, out int parsed) || parsed < 1))
                    throw new InvalidOperationException(key + " must be a positive integer.");
            if (parts.ContainsKey("COUNT") && parts.ContainsKey("UNTIL"))
                throw new InvalidOperationException("Choose an occurrence count or an end date, not both.");
            if (parts.TryGetValue("UNTIL", out var until) && !DateTime.TryParseExact(until, "yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out _))
                throw new InvalidOperationException("Recurrence end must be a UTC iCalendar date-time.");
            _ = new RecurrencePattern(rule); // Reuse the domain's existing RFC5545 parser.
            return string.Join(";", new[] { "FREQ=" + frequency }.Concat(parts.Where(part => part.Key != "FREQ").Select(part => part.Key + "=" + part.Value)));
        }

        public static List<DateTime> GetDates(ScanPay.DataModel.Model.ClassSchedule schedule, DateTime firstStart, DateTime from, int maximum = 500)
        {
            if (schedule.Frequency.Equals("onetime", StringComparison.OrdinalIgnoreCase))
                return firstStart >= from ? new List<DateTime> { firstStart } : new List<DateTime>();
            string rule = ValidateRule(schedule.RecurrenceRule ?? "");
            string zone = schedule.TimeZone ?? "";
            if (zone.Length > 0) TimeZoneInfo.FindSystemTimeZoneById(zone);
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(zone);
            var localStart = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(firstStart, DateTimeKind.Utc), timeZone);
            var localFrom = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(from, DateTimeKind.Utc), timeZone);
            var calendarEvent = new CalendarEvent
            {
                DtStart = new CalDateTime(DateTime.SpecifyKind(localStart, DateTimeKind.Unspecified), zone),
                RecurrenceRules = new List<RecurrencePattern> { new RecurrencePattern(rule) }
            };
            // DTSTART never moves to the query date: INTERVAL and COUNT remain anchored.
            return calendarEvent.GetOccurrences(new CalDateTime(DateTime.SpecifyKind(localFrom, DateTimeKind.Unspecified), zone))
                .Take(maximum).Select(item => item.Period.StartTime.AsUtc).ToList();
        }
    }
}
