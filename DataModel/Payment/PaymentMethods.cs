using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class PaymentMethods
    {
        public enum Method
        {
            NA = -1,
            Cash = 1,
            ChargeCard = 2,
            DebitCard = 3,
            Ach = 4,
            Crypto = 5,
            CannabisCard = 6,
            GiftCard = 7,
            RewardsCard = 8,
            CashCard = 9,
            RewardsPoints = 10,
            Discount = 11,
            ExternalContribution = 12,
            Transfer = 13,
            Credit = 14,
            Venmo = 15,
            PayPal = 16,
            Zelle = 17,
            BankTransfer = 18,
            NoPayment = 19,
            PayPalCommercePayPal = 20,
            PayPalCommerceVenmo = 21,
        }

        public static List<string> AvailableMethods()
        {
            return new List<string>()
            {
                "Cash",
                "Charge Card",
                "Debit Card",
                "Ach",
                "Crypto",
                "Cannabis Card",
                "Gift Card",
                "Rewards Card",
                "Cash Card",
                "Rewards Points",
                "Discount",
                "Venmo",
                "PayPal",
                "Zelle"
            };
        }

        public static Method StringToMethod(string method)
        {
            Method paymentMethod = Method.NA;

            string lowerCase = FormatValue.Replace(method.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "cash": paymentMethod = Method.Cash; break;
                case "charge_card": paymentMethod = Method.ChargeCard; break;
                case "debit_card": paymentMethod = Method.DebitCard; break;
                case "ach": paymentMethod = Method.Ach; break;
                case "crypto": paymentMethod = Method.Crypto; break;
                case "cannabis_card": paymentMethod = Method.CannabisCard; break;
                case "gift_card": paymentMethod = Method.GiftCard; break;
                case "rewards_card": paymentMethod = Method.RewardsCard; break;
                case "cash_card": paymentMethod = Method.CashCard; break;
                case "rewards_points": paymentMethod = Method.RewardsPoints; break;
                case "discount": paymentMethod = Method.Discount; break;
                case "external_contribution": paymentMethod = Method.ExternalContribution; break;
                case "transfer": paymentMethod = Method.Transfer; break;
                case "credit": paymentMethod = Method.Credit; break;
                case "venmo": paymentMethod = Method.Venmo; break;
                case "paypal": paymentMethod = Method.PayPal; break;
                case "zelle": paymentMethod = Method.Zelle; break;
                case "bank_transfer": paymentMethod = Method.BankTransfer; break;
                case "no_payment": paymentMethod = Method.NoPayment; break;
                case "paypal_commerce_paypal": paymentMethod = Method.PayPalCommercePayPal; break;
                case "paypal_commerce_venmo": paymentMethod = Method.PayPalCommerceVenmo; break;
                default: paymentMethod = Method.NA; break;
            }

            return paymentMethod;
        }

        public static string MethodToString(Method method)
        {
            string methodString = "na";

            switch (method)
            {
                case Method.Cash: methodString = "cash"; break;
                case Method.ChargeCard: methodString = "charge_card"; break;
                case Method.DebitCard: methodString = "debit_card"; break;
                case Method.GiftCard: methodString = "gift_card"; break;
                case Method.Ach: methodString = "ach"; break;
                case Method.Crypto: methodString = "crypto"; break;
                case Method.CannabisCard: methodString = "cannabis_card"; break;
                case Method.RewardsCard: methodString = "rewards_card"; break;
                case Method.CashCard: methodString = "cash_card"; break;
                case Method.RewardsPoints: methodString = "rewards_points"; break;
                case Method.Discount: methodString = "discount"; break;
                case Method.ExternalContribution: methodString = "external_contribution"; break;
                case Method.Transfer: methodString = "transfer"; break;
                case Method.Credit: methodString = "credit"; break;
                case Method.Venmo: methodString = "venmo"; break;
                case Method.PayPal: methodString = "paypal"; break;
                case Method.Zelle: methodString = "zelle"; break;
                case Method.BankTransfer: methodString = "bank_transfer"; break;
                case Method.NoPayment: methodString = "no_payment"; break;
                case Method.PayPalCommercePayPal: methodString = "paypal_commerce_paypal"; break;
                case Method.PayPalCommerceVenmo: methodString = "paypal_commerce_venmo"; break;
                default: methodString = "na"; break;
            }

            return methodString;
        }

        public static string MethodToFriendlyString(Method method)
        {
            string methodString = "NA";

            switch (method)
            {
                case Method.Cash: methodString = "Cash"; break;
                case Method.ChargeCard: methodString = "Charge Card"; break;
                case Method.DebitCard: methodString = "Debit Card"; break;
                case Method.GiftCard: methodString = "Gift Card"; break;
                case Method.Ach: methodString = "Ach"; break;
                case Method.Crypto: methodString = "Crypto"; break;
                case Method.CannabisCard: methodString = "Cannabis Card"; break;
                case Method.RewardsCard: methodString = "Rewards Card"; break;
                case Method.CashCard: methodString = "Cash Card"; break;
                case Method.RewardsPoints: methodString = "Rewards Points"; break;
                case Method.Discount: methodString = "Discount"; break;
                case Method.Credit: methodString = "Credit"; break;
                case Method.ExternalContribution: methodString = "External Contribution"; break;
                case Method.Transfer: methodString = "Transfer"; break;
                case Method.Venmo: methodString = "Venmo"; break;
                case Method.PayPal: methodString = "PayPal"; break;
                case Method.PayPalCommerceVenmo: methodString = "Venmo"; break;
                case Method.PayPalCommercePayPal: methodString = "PayPal"; break;
                case Method.Zelle: methodString = "Zelle"; break;
                case Method.BankTransfer: methodString = "Bank Transfer"; break;
                default: methodString = "NA"; break;
            }

            return methodString;
        }
    }
}
