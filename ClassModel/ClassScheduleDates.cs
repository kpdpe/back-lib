using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ScanPay.Class.Model;

public static class ClassScheduleDates
{
    // Legacy Class dates and clocks are UTC containers. Do not use the Lambda's local zone.
    public static List<DateTime> GetUpcomingDates(RecurrencePattern pattern, DateTime firstStart,
        DateTime from, DateTime? endDate, DateTime nowUtc, int maximum = 500)
    {
        DateTime first = DateTime.SpecifyKind(firstStart, DateTimeKind.Utc);
        DateTime lower = DateTime.SpecifyKind(from, DateTimeKind.Utc);
        if (lower < nowUtc) lower = nowUtc;
        if (lower < first) lower = first;
        DateTime? end = endDate.HasValue
            ? DateTime.SpecifyKind(endDate.Value.Date.AddDays(1), DateTimeKind.Utc) : null;
        if (end.HasValue && lower >= end.Value) return new List<DateTime>();

        var calendarEvent = new CalendarEvent
        {
            DtStart = new CalDateTime(first, "UTC"),
            RecurrenceRules = new List<RecurrencePattern> { pattern }
        };
        // Keep DTSTART at the saved start so interval and finite-count rules stay anchored.
        return calendarEvent.GetOccurrences(new CalDateTime(lower, "UTC"))
            .Select(occurrence => occurrence.Period.StartTime.AsUtc)
            .Where(instant => instant >= lower)
            .TakeWhile(instant => !end.HasValue || instant < end.Value)
            .Take(maximum)
            .ToList();
    }
}
