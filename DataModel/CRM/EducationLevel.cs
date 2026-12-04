using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class EducationLevel
    {
        public enum Level
        {
            HighSchool = 1,
            SomeCollege = 2,
            Bachelor = 3,
            Master = 4,
            Doctoral = 5,
            Other = 6,
        }

        public static Level StringToLevel(string levelString)
        {
            Level level = Level.Other;

            string lowerCase = FormatValue.Replace(levelString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "highschool": level = Level.HighSchool; break;
                case "somecollege": level = Level.SomeCollege; break;
                case "bachelor": level = Level.Bachelor; break;
                case "master": level = Level.Master; break;
                case "doctoral": level = Level.Doctoral; break;
                case "other": level = Level.Other; break;
                default: level = Level.Other; break;
            }

            return level;
        }

        public static string LevelToString(Level levelType)
        {
            string typeString = "other";

            switch (levelType)
            {
                case Level.Other: typeString = "other"; break;
                case Level.HighSchool: typeString = "highschool"; break;
                case Level.SomeCollege: typeString = "somecollege"; break;
                case Level.Bachelor: typeString = "bachelor"; break;
                case Level.Master: typeString = "master"; break;
                case Level.Doctoral: typeString = "doctoral"; break;
                default: typeString = "other"; break;
            }

            return typeString;
        }
    }
}
