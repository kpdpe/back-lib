using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class RecurringFrequency
    {
        public enum Frequency 
        { 
            Onetime=0, Monthly = 1, Weekly = 2, BiWeekly = 3, FirstPlusSixteen = 4, Yearly = 5, Daily=6, Quarterly=7
        }

        public static string FrequencyToString(Frequency frequency)
        {
            string frequencyString = "onetime";

            switch (frequency)
            {
                case Frequency.Onetime:
                    frequencyString = "onetime";
                    break;

                case Frequency.Monthly:
                    frequencyString = "monthly";
                    break;

                case Frequency.Weekly:
                    frequencyString = "weekly";
                    break;

                case Frequency.BiWeekly:
                    frequencyString = "bi-weekly";
                    break;

                case Frequency.FirstPlusSixteen:
                    frequencyString = "1st and 16th";
                    break;

                case Frequency.Yearly:
                    frequencyString = "annually";
                    break;

                case Frequency.Daily:
                    frequencyString = "daily";
                    break;

                case Frequency.Quarterly:
                    frequencyString = "quarterly";
                    break;
            }

            return frequencyString;
        }

        public static string FrequencyToFriendlyString(Frequency frequency)
        {
            string frequencyString = "One Time";

            switch (frequency)
            {
                case Frequency.Onetime:
                    frequencyString = "One Time";
                    break;

                case Frequency.Monthly:
                    frequencyString = "Monthly";
                    break;

                case Frequency.Weekly:
                    frequencyString = "Weekly";
                    break;

                case Frequency.BiWeekly:
                    frequencyString = "Bi-Weekly";
                    break;

                case Frequency.FirstPlusSixteen:
                    frequencyString = "1st and 16th";
                    break;

                case Frequency.Yearly:
                    frequencyString = "Annually";
                    break;

                case Frequency.Daily:
                    frequencyString = "Daily";
                    break;

                case Frequency.Quarterly:
                    frequencyString = "Quarterly";
                    break;
            }

            return frequencyString;
        }

        public static Frequency StringToFrequency(string frequencyString)
        {
            Frequency frequency = Frequency.Monthly;

            switch (frequencyString.ToLower().Trim())
            {
                case "onetime":
                    frequency = Frequency.Onetime;
                    break;

                case "monthly":
                    frequency = Frequency.Monthly;
                    break;

                case "weekly":
                    frequency = Frequency.Weekly;
                    break;

                case "bi-weekly":
                    frequency = Frequency.BiWeekly;
                    break;

                case "1st and 16th":
                    frequency = Frequency.FirstPlusSixteen;
                    break;

                case "annually":
                    frequency = Frequency.Yearly;
                    break;

                case "daily":
                    frequency = Frequency.Daily;
                    break;

                case "quarterly":
                    frequency = Frequency.Quarterly;
                    break;
            }

            return frequency;
        }

        public static List<string> AvailableUserFriendlyFrequencies()
        {
            return new List<string>()
            {
                "Onetime", "Monthly", "Weekly", "Bi-Weekly", "1st and 16th", "Annually", "Daily", "Quarterly"
            };
        }
    }
}
