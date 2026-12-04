using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class OperationLevel
    {
        public enum Level
        {
            NA = -1,
            Event = 0,
            Prize = 1
        }

        public static Level StringToLevel(string levelString)
        {
            Level level = Level.NA;

            string lowerCase = FormatValue.Replace(levelString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": level = Level.NA; break;
                case "event": level = Level.Event; break;
                case "prize": level = Level.Prize; break;
                default: level = Level.NA; break;
            }

            return level;
        }

        public static string LevelToString(Level level)
        {
            string levelString = "na";

            switch (level)
            {
                case Level.NA: levelString = "na"; break;
                case Level.Event: levelString = "event"; break;
                case Level.Prize: levelString = "prize"; break;
                default: levelString = "na"; break;
            }

            return levelString;
        }
    }
}
