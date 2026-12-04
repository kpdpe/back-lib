using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ChatType
    {
        public enum Type
        {
            Web = 0,
            App = 1,
            AIJourney = 2,
            AIUtility = 3
        }

        public static Type StringToType(string type)
        {
            Type chatType = Type.Web;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "web": chatType = Type.Web; break;
                case "app": chatType = Type.App; break;
                case "ai_journey": chatType = Type.AIJourney; break;
                case "ai_utility": chatType = Type.AIUtility; break;
                default: chatType = Type.Web; break;
            }

            return chatType;
        }

        public static string TypeToString(Type chatType)
        {
            string typeString = "web";

            switch (chatType)
            {
                case Type.Web: typeString = "web"; break;
                case Type.App: typeString = "app"; break;
                case Type.AIJourney: typeString = "ai_journey"; break;
                case Type.AIUtility: typeString = "ai_utility"; break;
                default: typeString = "web"; break;
            }

            return typeString;
        }
    }
}
