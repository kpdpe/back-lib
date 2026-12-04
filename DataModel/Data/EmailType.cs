using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class EmailType
    {
        public enum Type
        {
            NA = -1,
            Platform = 0,
            AdHoc = 1,
            Schedule = 2,
            Trigger = 3,
            Selection = 4, 
            All = 5,
            OutreachSchedule = 6,
            Marketing = 7,
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "platform": type = Type.Platform; break;
                case "ad-hoc": type = Type.AdHoc; break;
                case "schedule": type = Type.Schedule; break;
                case "outreach-schedule": type = Type.OutreachSchedule; break;
                case "marketing": type = Type.Marketing; break;
                case "trigger": type = Type.Trigger; break;
                case "selection": type = Type.Selection; break;
                case "all": type = Type.All; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(EmailType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Platform: typeString = "platform"; break;
                case Type.AdHoc: typeString = "ad-hoc"; break;
                case Type.Schedule: typeString = "schedule"; break;
                case Type.OutreachSchedule: typeString = "outreach-schedule"; break;
                case Type.Marketing: typeString = "marketing"; break;
                case Type.Trigger: typeString = "trigger"; break;
                case Type.Selection: typeString = "selection"; break;
                case Type.All: typeString = "all"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
