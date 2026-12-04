using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public abstract class BusinessDays
    {
        protected readonly Func<DateTime> _today;

        public BusinessDays(Func<DateTime>? todayProvider = null)
        {
            _today = todayProvider ?? (() => DateTime.Today);
        }

        protected abstract HashSet<DateTime> GetHolidays(int year);
    }

    public class USBusinessDays : BusinessDays
    {
        public USBusinessDays(Func<DateTime>? todayProvider = null) :
            base(todayProvider)
        {
        }

        // force explicit creation 
        protected USBusinessDays()
        {
        }

        /* ---------------- Public API ---------------- */
        public bool IsBusinessDay(DateTime date)
        {
            var d = date.Date;
            return IsWeekday(d) && !GetHolidays(d.Year).Contains(d);
        }

        public DateTime BusinessDaysFromToday(int businessDays)
            => AddBusinessDays(_today(), businessDays);

        public DateTime AddBusinessDays(DateTime start, int businessDays)
        {
            if (businessDays == 0)
                return AdjustToBusinessDay(start, forward: true);

            int direction = businessDays > 0 ? 1 : -1;
            int remaining = Math.Abs(businessDays);

            var current = AdjustToBusinessDay(start, forward: direction > 0);

            while (remaining > 0)
            {
                current = current.AddDays(direction);
                if (IsBusinessDay(current))
                    remaining--;
            }

            return current;
        }

        public DateTime NextBusinessDay(DateTime date)
            => AdjustToBusinessDay(date, forward: true);

        public DateTime PreviousBusinessDay(DateTime date)
            => AdjustToBusinessDay(date, forward: false);

        /* ---------------- Core Logic ---------------- */

        private static bool IsWeekday(DateTime d)
            => d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday;

        private DateTime AdjustToBusinessDay(DateTime date, bool forward)
        {
            var d = date.Date;
            int step = forward ? 1 : -1;

            while (!IsBusinessDay(d))
                d = d.AddDays(step);

            return d;
        }

        /* ---------------- Holidays ---------------- */

        protected DateTime Observe(DateTime holiday)
        {
            return holiday.DayOfWeek switch
            {
                DayOfWeek.Saturday => holiday.AddDays(-1),
                DayOfWeek.Sunday => holiday.AddDays(1),
                _ => holiday
            };
        }

        protected DateTime NthWeekday(int year, int month, DayOfWeek day, int nth)
        {
            var first = new DateTime(year, month, 1);
            int offset = ((int)day - (int)first.DayOfWeek + 7) % 7;
            return first.AddDays(offset + (nth - 1) * 7);
        }

        protected DateTime LastWeekday(int year, int month, DayOfWeek day)
        {
            var last = new DateTime(year, month, DateTime.DaysInMonth(year, month));
            int offset = ((int)last.DayOfWeek - (int)day + 7) % 7;
            return last.AddDays(-offset);
        }

        protected override HashSet<DateTime> GetHolidays(int year)
        {
            var holidays = new HashSet<DateTime>
            {
                Observe(new DateTime(year, 1, 1)),   // New Year's Day
                NthWeekday(year, 1, DayOfWeek.Monday, 3),  // MLK Day
                NthWeekday(year, 2, DayOfWeek.Monday, 3),  // Presidents Day
                LastWeekday(year, 5, DayOfWeek.Monday),   // Memorial Day
                Observe(new DateTime(year, 6, 19)),  // Juneteenth
                Observe(new DateTime(year, 7, 4)),   // Independence Day
                NthWeekday(year, 9, DayOfWeek.Monday, 1),  // Labor Day
                NthWeekday(year, 10, DayOfWeek.Monday, 2), // Columbus Day
                Observe(new DateTime(year, 11, 11)), // Veterans Day
                NthWeekday(year, 11, DayOfWeek.Thursday, 4), // Thanksgiving
                Observe(new DateTime(year, 12, 25)), // Christmas
            };

            return holidays;
        }
    }
}
