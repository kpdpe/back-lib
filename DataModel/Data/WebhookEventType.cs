using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class WebhookEventType
    {
        public enum Type
        {
            NA=-1,
            Giving=0,
            PayReceipt=1,
            PayBill=2,
            Chargeback=3
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "giving": type = Type.Giving; break;
                case "pay_receipt": type = Type.PayReceipt; break;
                case "pay_bill": type = Type.PayBill; break;
                case "chargeback": type = Type.Chargeback; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(WebhookEventType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Giving: typeString = "giving"; break;
                case Type.PayReceipt: typeString = "pay_receipt"; break;
                case Type.PayBill: typeString = "pay_bill"; break;
                case Type.Chargeback: typeString = "chargeback"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(WebhookEventType.Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.NA: typeString = "NA"; break;
                case Type.Giving: typeString = "Giving"; break;
                case Type.PayReceipt: typeString = "Pay Receipt"; break;
                case Type.PayBill: typeString = "Pay Bill"; break;
                case Type.Chargeback: typeString = "Chargeback"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
