using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class BillingCycle
    {
        public enum Frequency
        {
            Monthly = 0,
            Annually = 1,
            Quarterly =2,
            SemiAnnually = 3,
        }

        public static Frequency StringToFrequency(string frequencyString)
        {

            Frequency frequency = Frequency.Monthly;

            string lowerCase = FormatValue.Replace(frequencyString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "monthly": frequency = Frequency.Monthly; break;
                case "annually": frequency = Frequency.Annually; break;
                case "quarterly": frequency = Frequency.Quarterly; break;
                case "semi_annually": frequency = Frequency.SemiAnnually; break;
                default: frequency = Frequency.Monthly; break;
            }

            return frequency;
        }

        public static string FrequencyToString(BillingCycle.Frequency frequency)
        {
            string frequencyString = "monthly";

            switch (frequency)
            {
                case Frequency.Monthly: frequencyString = "monthly"; break;
                case Frequency.Annually: frequencyString = "annually"; break;
                case Frequency.Quarterly: frequencyString = "quarterly"; break;
                case Frequency.SemiAnnually: frequencyString = "semi_annually"; break;
                default: frequencyString = "basic"; break;
            }

            return frequencyString;
        }
    }
}
