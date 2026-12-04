using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DisputeStatusType
    {
        public enum Type
        {
            NA = -1,
            WarningNeedsResponse = 0,
            WarningUnderReview = 1,
            WarningClosed = 2,
            NeedsResponse = 3,
            UnderReview = 4,
            Won = 5,
            Lost = 6
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "warning_needs_response": type = Type.WarningNeedsResponse; break;
                case "warning_under_review": type = Type.WarningUnderReview; break;
                case "warning_closed": type = Type.WarningClosed; break;
                case "needs_response": type = Type.NeedsResponse; break;
                case "under_review": type = Type.UnderReview; break;
                case "won": type = Type.Won; break;
                case "lost": type = Type.Lost; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.WarningNeedsResponse: typeString = "warning_needs_response";  break;
                case Type.WarningUnderReview: typeString = "warning_under_review"; break;
                case Type.WarningClosed: typeString = "warning_closed"; break;
                case Type.NeedsResponse: typeString = "needs_response"; break;
                case Type.UnderReview: typeString = "under_review"; break;
                case Type.Won: typeString = "won"; break;
                case Type.Lost: typeString = "lost"; break;
                default: type = Type.NA; break;
            }

            return typeString;
        }
    }
}
