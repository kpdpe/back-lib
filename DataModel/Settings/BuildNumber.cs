using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class BuildNumber
    {
        // MAJOR_VERSION.MINOR_VERSION.REVISION -> 1.000.001
        [JsonProperty("major_version")]
        public int MajorVersion { get; set; } = 0;

        [JsonProperty("minor_version")]
        public int MinorVersion { get; set; } = 0;

        [JsonProperty("revision")]
        public int Revision { get; set; } = 0;

        protected string PadLeadingZeroString(int number)
        {
            return string.Format("{0:000}", number);
        }

        public string GetBuildNumber()
        {
            return $"{PadLeadingZeroString(MajorVersion)}.{PadLeadingZeroString(MinorVersion)}.{PadLeadingZeroString(Revision)}";
        }

        public string IncrementBuild()
        {
            ++Revision;
            if (Revision >= 1000)
            {
                Revision = 0;
                ++MinorVersion; 
            }

            if (MinorVersion >= 1000)
            {
                MinorVersion = 0;
                ++MajorVersion;
            }

            if (MajorVersion >= 1000)
            {
                MajorVersion = 0;
                MinorVersion = 0;
                Revision = 1;
            }

            return GetBuildNumber();
        }

        public static BuildNumber GetInstance(string buildNumber)
        {
            string[] numberParts = buildNumber.Split(".");
            // major version = numberParts[0], minor version = numberParts[1], revision = numberParts[2]
            int majorVersion = int.Parse(numberParts[0]);
            int minorVersion = int.Parse(numberParts[1]);
            int revision = int.Parse(numberParts[2]);

            return new BuildNumber()
            {
                MajorVersion = majorVersion,
                MinorVersion = minorVersion,
                Revision = revision
            };
        }
    }
}
