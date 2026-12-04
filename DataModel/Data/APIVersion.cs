using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class APIVersion
    {
        public enum Version
        {
            NA = -1,
            One = 0
        }

        public static Version StringToVersion(string versionString)
        {
            Version version = Version.NA;

            switch (versionString)
            {
                case "na": version = Version.NA; break;
                case "1.0": version = Version.One; break;
                default: version = Version.NA; break;
            }

            return version;
        }

        public static string VersionToString(APIVersion.Version version)
        {
            string versionString = "na";

            switch (version)
            {
                case Version.NA: versionString = "na"; break;
                case Version.One: versionString = "1.0"; break;
                default: versionString = "na"; break;
            }

            return versionString;
        }
    }
}
