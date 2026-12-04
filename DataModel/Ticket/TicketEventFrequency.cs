using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TicketEventFrequency
    {
        public enum Frequency { Once=0, Monthly = 1, Weekly=2, Daily=3 }

        public static string FrequencyToString(Frequency frequency)
        {
            string frequencyString = "once";

            switch (frequency)
            {
                case Frequency.Monthly:
                    frequencyString = "monthly";
                    break;

                case Frequency.Weekly:
                    frequencyString = "weekly";
                    break;

                case Frequency.Daily:
                    frequencyString = "daily";
                    break;

                case Frequency.Once:
                    frequencyString = "once";
                    break;
            }

            return frequencyString;
        }

        public static Frequency StringToFrequency(string frequencyString)
        {
            Frequency frequency = Frequency.Monthly;

            switch (frequencyString.ToLower().Trim())
            {
                case "monthly":
                    frequency = Frequency.Monthly;
                    break;

                case "weekly":
                    frequency = Frequency.Weekly;
                    break;

                case "daily":
                    frequency = Frequency.Daily;
                    break;

                case "once":
                    frequency = Frequency.Once;
                    break;
            }

            return frequency;
        }

        public static List<string> AvailableUserFriendlyFrequencies()
        {
            return new List<string>()
            {
                "Monthly", "Weekly", "Daily"
            };
        }
    }
}
