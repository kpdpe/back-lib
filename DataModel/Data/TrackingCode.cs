using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TrackingCode
    {
        [JsonProperty("label")]
        public string Label { get; set; } = DefaultValue.EMPTY_STRING;

        // comma delimited 
        [JsonProperty("codes")]
        public string Codes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("code_list")]
        public List<string> CodeList { get; set; } = new List<string>();
    }

    public class TrackingCodeConversion
    { 
        public const char CODE_DELIMITER = ',';

        public static List<string> ParseTrackingCodes(string codes)
        {
            List<string> codeList = new List<string>();

            if(FormatValue.NotEmptyValue(codes))
            {
                string[] parsedCodes = codes.Split(CODE_DELIMITER);
                if (FormatValue.NotNull(parsedCodes))
                {
                    codeList = parsedCodes.ToList();
                }
            }

            return codeList;
        }

        public static string PackageTrackingCodes(List<string> codeList)
        {
            string packageCode = "";

            if (FormatValue.NotNull(codeList)) 
            {
                packageCode = string.Join(CODE_DELIMITER, codeList);
            }

            return packageCode;
        }
    }
}
