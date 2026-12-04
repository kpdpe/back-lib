using ScanPay.Utility.Model;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace ScanPay.DataModel.Model
{
    public static class CriticalErrorHash
    {
        public static string Build(CentralizeLoggingEvent evt)
        {
            string raw =
                $"{evt.Environment}|{evt.ServiceName}|{evt.Operation}|{evt.ExceptionType}|{Normalize(evt.ExceptionMessage)}";

            using var sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return Convert.ToHexString(hash);
        }

        private static string Normalize(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "";

            string s = input.Trim();
            s = Regex.Replace(s, @"\b[0-9a-fA-F]{8}\-[0-9a-fA-F\-]{27,}\b", "{guid}");
            s = Regex.Replace(s, @"\b\d{4,}\b", "{n}");
            s = Regex.Replace(s, @"\s+", " ");

            return s;
        }
    }
}