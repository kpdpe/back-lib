using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class TransmitMethod
    {
        public enum Method
        {
            NA=-1,
            TopupThenPayout=0,
            CollectThenPayout=1,
            SellerCollectsDirectly=2
        }

        public static Method StringToMethod(string methodString)
        {
            Method method = Method.NA;

            // convert to lowercase and replace empty space to underscore to handle friendly name 
            string lowerCase = FormatValue.Replace(methodString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "topup": method = Method.TopupThenPayout; break;
                case "collect": method = Method.CollectThenPayout; break;
                case "collect_directly": method = Method.SellerCollectsDirectly; break;
                default: method = Method.NA; break;
            }

            return method;
        }

        public static string MethodToString(TransmitMethod.Method method)
        {
            string methodString = "na";

            switch (method)
            {
                case Method.CollectThenPayout: methodString = "topup"; break;
                case Method.TopupThenPayout: methodString = "collect"; break;
                case Method.SellerCollectsDirectly: methodString = "collect_directly"; break;
                default: methodString = "na"; break;
            }

            return methodString;
        }

        public static string MethodToFriendlyString(TransmitMethod.Method method)
        {
            string methodString = "NA";

            switch (method)
            {
                case Method.CollectThenPayout: methodString = "Topup"; break;
                case Method.TopupThenPayout: methodString = "Collect"; break;
                case Method.SellerCollectsDirectly: methodString = "Collect Directly"; break;
                default: methodString = "na"; break;
            }

            return methodString;
        }
    }
}
