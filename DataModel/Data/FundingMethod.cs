using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class FundingMethod
    {
        public enum Method
        {
            NA,
            Cash,
            ChargeCard,
            DebitCard,
            Ach,
            Crypto
        }
        public static Method StringToMethod(string method)
        {
            Method fundingMethod = Method.NA;

            string lowerCase = FormatValue.Replace(method.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "cash": fundingMethod = Method.Cash; break;
                case "charge_card": fundingMethod = Method.ChargeCard; break;
                case "debit_card": fundingMethod = Method.DebitCard; break;
                case "ach": fundingMethod = Method.Ach; break;
                case "crypto": fundingMethod = Method.Crypto; break;
                default: fundingMethod = Method.NA; break;
            }

            return fundingMethod;
        }

        public static string MethodToString(FundingMethod.Method method)
        {
            string methodString = "na";

            switch (method)
            {
                case Method.Cash: methodString = "cash"; break;
                case Method.ChargeCard: methodString = "charge_card"; break;
                case Method.DebitCard: methodString = "debit_card"; break;
                case Method.Ach: methodString = "ach"; break;
                case Method.Crypto: methodString = "crypto"; break;
                default: methodString = "na"; break;
            }

            return methodString;
        }

        public static string MethodToFriendlyString(FundingMethod.Method method)
        {
            string methodString = "NA";

            switch (method)
            {
                case Method.Cash: methodString = "Cash"; break;
                case Method.ChargeCard: methodString = "Charge Card"; break;
                case Method.DebitCard: methodString = "Debit Card"; break;
                case Method.Ach: methodString = "Ach"; break;
                case Method.Crypto: methodString = "Crypto"; break;
                default: methodString = "NA"; break;
            }

            return methodString;
        }
    }
}
