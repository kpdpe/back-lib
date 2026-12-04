using ScanPay.Utility.Model;

namespace ScanPay.DataModel.Model
{
    public class MembershipType
    {
        public enum Type
        {
            NA = -1,
            BasicMembership = 0,
            PlusMembership = 1,
            PremiumMembership = 2,
            PremiumPlusMembership = 3
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "basic_membership": type = Type.BasicMembership; break;
                case "plus_membership": type = Type.PlusMembership; break;
                case "premium_membership": type = Type.PremiumMembership; break;
                case "premium_plus_membership": type = Type.PremiumPlusMembership; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(MembershipType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.BasicMembership: typeString = "basic_membership"; break;
                case Type.PlusMembership: typeString = "plus_membership"; break;
                case Type.PremiumMembership: typeString = "premium_membership"; break;
                case Type.PremiumPlusMembership: typeString = "premium_plus_membership"; break;
                default: type = Type.NA; break;
            }

            return typeString;
        }
    }
}
