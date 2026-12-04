using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class WeekDay
    {
        public enum Day
        {
            Sunday = 0,
            Monday = 1,
            Tuesday = 2,
            Wednesday = 3,
            Thursday = 4,
            Friday = 5,
            Saturday = 6
        }

        public static Day StringToDay(string dayString)
        {

            Day day = Day.Sunday;

            string lowerCase = FormatValue.Replace(dayString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "sunday": day = Day.Sunday; break;
                case "monday": day = Day.Monday; break;
                case "tuesday": day = Day.Tuesday; break;
                case "wednesday": day = Day.Wednesday; break;
                case "thursday": day = Day.Thursday; break;
                case "friday": day = Day.Friday; break;
                case "saturday": day = Day.Saturday; break;
                default: day = Day.Sunday; break;
            }

            return day;
        }

        public static string DayToString(WeekDay.Day day)
        {
            string dayString = "sunday";

            switch (day)
            {
                case Day.Sunday: dayString = "sunday"; break;
                case Day.Monday: dayString = "monday"; break;
                case Day.Tuesday: dayString = "tuesday"; break;
                case Day.Wednesday: dayString = "wednesday"; break;
                case Day.Thursday: dayString = "thursday"; break;
                case Day.Friday: dayString = "friday"; break;
                case Day.Saturday: dayString = "saturday"; break;
                default: dayString = "sunday"; break;
            }

            return dayString;
        }

        public static string DayToFriendlyString(WeekDay.Day day)
        {
            string dayString = "sunday";

            switch (day)
            {
                case Day.Sunday: dayString = "sunday"; break;
                case Day.Monday: dayString = "monday"; break;
                case Day.Tuesday: dayString = "tuesday"; break;
                case Day.Wednesday: dayString = "wednesday"; break;
                case Day.Thursday: dayString = "thursday"; break;
                case Day.Friday: dayString = "friday"; break;
                case Day.Saturday: dayString = "saturday"; break;
                default: dayString = "sunday"; break;
            }

            return dayString;
        }
    }
}
