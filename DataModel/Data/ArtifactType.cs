using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class ArtifactType
    {
        public enum Type
        {
            NA=-1,
            Code=0,
            Infrastructure=1,
            BulletinMessage=2,
            BulletinVideo=3,
            BulletinImage=4
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "code": type = Type.Code; break;
                case "infrastructure": type = Type.Infrastructure; break;
                case "bulletin_message": type = Type.BulletinMessage; break;
                case "bulletin_image": type = Type.BulletinImage; break;
                case "bulletin_video": type = Type.BulletinVideo; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Code: typeString = "code"; break;
                case Type.Infrastructure: typeString = "infrastructure"; break;
                case Type.BulletinMessage: typeString = "bulletin_message"; break;
                case Type.BulletinImage: typeString = "bulletin_image"; break;
                case Type.BulletinVideo: typeString = "bulletin_video"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
