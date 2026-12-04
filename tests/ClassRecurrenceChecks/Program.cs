using Ical.Net.DataTypes;
using ScanPay.Class.Model;

int checks = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); checks++; }
DateTime Utc(int year, int month, int day, int hour = 16) => new(year, month, day, hour, 0, 0, DateTimeKind.Utc);
var monthly = new RecurrencePattern("FREQ=MONTHLY;INTERVAL=1;BYDAY=SA;BYSETPOS=2");
var dates = ClassScheduleDates.GetUpcomingDates(monthly, Utc(2026, 1, 10), Utc(2026, 1, 10), Utc(2027, 10, 31, 0), Utc(2026, 10, 23));
Check(dates.Count == 12, "All twelve remaining monthly sessions returned");
Check(dates[0] == Utc(2026, 11, 14), "Next session is November 14");
Check(dates[^1] == Utc(2027, 10, 9), "Last second-Saturday session is October 9");
Check(dates.All(d => d.DayOfWeek == DayOfWeek.Saturday && d.Day >= 8 && d.Day <= 14 && d.Kind == DateTimeKind.Utc), "Weekday position and UTC clock preserved");
var finite = new RecurrencePattern("FREQ=MONTHLY;BYDAY=SA;BYSETPOS=2;COUNT=10");
Check(ClassScheduleDates.GetUpcomingDates(finite, Utc(2026,1,10), Utc(2026,1,10), null, Utc(2026,10,23)).Count == 0, "Explicit count remains finite without end date");
var interval = new RecurrencePattern("FREQ=MONTHLY;INTERVAL=2;BYMONTHDAY=10");
var anchored = ClassScheduleDates.GetUpcomingDates(interval, Utc(2026,1,10), Utc(2026,10,23), Utc(2027,1,10,0), Utc(2026,10,23));
Check(anchored.SequenceEqual(new[] { Utc(2026,11,10), Utc(2027,1,10) }), "Intervals remain anchored and end day is inclusive");
Check(ClassScheduleDates.GetUpcomingDates(monthly, Utc(2026,1,10), Utc(2027,11,1), Utc(2027,10,31,0), Utc(2026,10,23)).Count == 0, "No sessions after saved end");
var lastDay = new RecurrencePattern("FREQ=MONTHLY;BYMONTHDAY=-1");
var last = ClassScheduleDates.GetUpcomingDates(lastDay, Utc(2026,1,31), Utc(2027,10,1), Utc(2027,10,31,0), Utc(2026,10,23));
Check(last.SequenceEqual(new[] { Utc(2027,10,31) }), "October 31 session included");
Console.WriteLine($"{checks} recurrence checks passed.");
