using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class BulletinType
    {
        public enum Type
        {
            NA = -1,
            Image = 0,
            Text = 1,
            Video = 2
        }

        public static Type StringToType(string type)
        {
            Type bulletinType = Type.NA;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "image": bulletinType = Type.Image; break;
                case "text": bulletinType = Type.Text; break;
                case "video": bulletinType = Type.Video; break;
                default: bulletinType = Type.NA; break;
            }

            return bulletinType;
        }

        public static string TypeToString(BulletinType.Type bulletinType)
        {
            string typeString = "na";

            switch (bulletinType)
            {
                case Type.Image: typeString = "image"; break;
                case Type.Text: typeString = "text"; break;
                case Type.Video: typeString = "video"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
