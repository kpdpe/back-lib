using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class DefaultValue
    {
        public static readonly string EMPTY_STRING = " ";
        public const string EMPTY_JSON_OBJECT = "{}";
        public const string EMPTY_JSON_ARRAY = "[]";

        public static bool EmptyValue(string attribute)
        {
            return string.IsNullOrWhiteSpace(attribute);
        }

        public static DateTime UtcNow()
        {
            return DateTime.UtcNow;
        }

        public static DateTime MinValue()
        {
            return DateTime.MinValue;
        }

        public static DateTime MaxValue()
        {
            return DateTime.MaxValue;
        }
    }
}
