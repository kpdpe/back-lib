using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class MessageStatus
    {
        public enum Type
        {
            NA=-1,
            All=0,
            New=1,
            Read=2,
            Archived=3
        }

        public static Type StatusToType(string type)
        {
            Type statusType = Type.NA;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": statusType = Type.NA; break;
                case "all": statusType = Type.All; break;
                case "new": statusType = Type.New; break;
                case "read": statusType = Type.Read; break;
                case "archived": statusType = Type.Archived; break;
                default: statusType = Type.NA; break;
            }

            return statusType;
        }

        public static string StatusToString(MessageStatus.Type statusType)
        {
            string typeString = "na";

            switch (statusType)
            {
                case Type.NA: typeString = "na"; break;
                case Type.New: typeString = "new"; break;
                case Type.Read: typeString = "read"; break;
                case Type.Archived: typeString = "archived"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string StatusToFriendlyString(MessageStatus.Type statusType)
        {
            string typeString = "NA";

            switch (statusType)
            {
                case Type.NA: typeString = "NA"; break;
                case Type.New: typeString = "New"; break;
                case Type.Read: typeString = "Read"; break;
                case Type.Archived: typeString = "Archived"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
