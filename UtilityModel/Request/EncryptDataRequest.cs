using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class EncryptionMethod
    {
        public enum Method
        {
            NA = -1,
            AES = 0,
            RIJNDAEL = 1,
            HASH = 2,
            DES = 3,
            RC2 = 4,
            TRIPLEDES = 5
        }

        public static Method StringToMethod(string methodString)
        {

            Method method = Method.NA;

            string lowerCase = FormatValue.Replace(methodString.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "na": method = Method.NA; break;
                case "aes": method = Method.AES; break;
                case "rijndael": method = Method.RIJNDAEL; break;
                case "hash": method = Method.HASH; break;
                case "des": method = Method.DES; break;
                case "rc2": method = Method.RC2; break;
                case "tripledes": method = Method.TRIPLEDES; break;

                default: method = Method.NA; break;
            }

            return method;
        }

        public static string MethodToString(EncryptionMethod.Method method)
        {
            string methodString = "na";

            switch (method)
            {
                case Method.NA: methodString = "na"; break;
                case Method.AES: methodString = "aes"; break;
                case Method.RIJNDAEL: methodString = "rijndael"; break;
                case Method.HASH: methodString = "hash"; break;
                case Method.DES: methodString = "des";  break;
                case Method.RC2: methodString = "rc2"; break;
                case Method.TRIPLEDES: methodString = "tripledes"; break;
                default: methodString = "na"; break;
            }

            return methodString;
        }
    }

    public class EncryptDataRequest : LambdaRequest
    {
        // method used to encrypt data 
        [JsonProperty("method")]
        public string Method { get; set; } = EncryptionMethod.MethodToString(EncryptionMethod.Method.RIJNDAEL);

        // is data field encrypted
        [JsonProperty("is_encrypted")]
        public bool IsEncrypted { get; set; } = false;

        // encryption data 
        [JsonProperty("data")]
        public string Data { get; set; } = DefaultValue.EMPTY_STRING;

        // any salt to add to the data for encryption - no need for hash method
        [JsonProperty("salt")]
        public string Salt { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
