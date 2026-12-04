using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class ProcessorType
    {
        public enum Type
        {
            NA = -1,
            Stripe = 0,
            Braintree = 1,
            PayPalCommerce = 2,
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;
            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "stripe": type = Type.Stripe; break;
                case "braintree": type = Type.Braintree; break;
                case "paypal_commerce": type = Type.PayPalCommerce; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(ProcessorType.Type type)
        {
            string typeString = "na";
            switch (type)
            {
                case Type.Stripe: typeString = "stripe"; break;
                case Type.Braintree: typeString = "braintree"; break;
                case Type.PayPalCommerce: typeString = "paypal_commerce"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(ProcessorType.Type type)
        {
            string typeString = "NA";
            switch (type)
            {
                case Type.Stripe: typeString = "Stripe"; break;
                case Type.Braintree: typeString = "Braintree"; break;
                case Type.PayPalCommerce: typeString = "PayPal Commerce"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }

        public enum ProcessingMethod
        {
            NA = -1,
            ChargeCard = 0,
            Ach = 1,
            Crypto = 2,
            Venmo = 3,
            PayPal = 4,
            PayPalCommercePayPal = 5,
            PayPalCommerceVenmo = 6,
        }

        public static ProcessingMethod StringToProcessingMethod(string method)
        {
            ProcessingMethod processingMethod = ProcessingMethod.NA;

            string lowerCase = FormatValue.Replace(method.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "paypal_commerce_paypal": processingMethod = ProcessingMethod.PayPalCommercePayPal; break;
                case "paypal_commerce_venmo": processingMethod = ProcessingMethod.PayPalCommerceVenmo; break;
                case "paypal": processingMethod = ProcessingMethod.PayPal; break;
                case "venmo": processingMethod = ProcessingMethod.Venmo; break;
                case "crypto": processingMethod = ProcessingMethod.Crypto; break;
                case "charge_card": processingMethod = ProcessingMethod.ChargeCard; break;
                case "ach": processingMethod = ProcessingMethod.Ach; break;
                case "na": processingMethod = ProcessingMethod.NA; break;
                default: processingMethod = ProcessingMethod.NA; break;
            }

            return processingMethod;
        }

        public static string ProcessingMethodToString(ProcessorType.ProcessingMethod method)
        {
            string processingMethodString = "charge_card";

            switch (method)
            {
                case ProcessingMethod.Crypto: processingMethodString = "crypto"; break;
                case ProcessingMethod.Venmo: processingMethodString = "venmo"; break;
                case ProcessingMethod.PayPal: processingMethodString = "paypal"; break;
                case ProcessingMethod.PayPalCommercePayPal: processingMethodString = "paypal_commerce_paypal"; break;
                case ProcessingMethod.PayPalCommerceVenmo: processingMethodString = "paypal_commerce_venmo"; break;
                case ProcessingMethod.Ach: processingMethodString = "ach"; break;
                case ProcessingMethod.ChargeCard: processingMethodString = "charge_card"; break;
                case ProcessingMethod.NA: processingMethodString = "na"; break;
                default: processingMethodString = "na"; break;
            }

            return processingMethodString;
        }

        public static string ProcessingMethodToFriendlyString(ProcessorType.ProcessingMethod method)
        {
            string processingMethodString = "Charge Card";

            switch (method)
            {
                case ProcessingMethod.Crypto: processingMethodString = "Crypto"; break;
                case ProcessingMethod.Venmo: processingMethodString = "Venmo"; break;
                case ProcessingMethod.PayPalCommerceVenmo: processingMethodString = "Venmo"; break;
                case ProcessingMethod.PayPal: processingMethodString = "PayPal"; break;
                case ProcessingMethod.PayPalCommercePayPal: processingMethodString = "PayPal"; break;
                case ProcessingMethod.Ach: processingMethodString = "Ach"; break;
                case ProcessingMethod.ChargeCard: processingMethodString = "Charge Card"; break;
                case ProcessingMethod.NA: processingMethodString = "NA"; break;
                default: processingMethodString = "NA"; break;
            }

            return processingMethodString;
        }

        public enum CardProcessor
        {
            NA = -1,
            Stripe = 0,
        }

        public static CardProcessor StringToCardProcessor(string processor)
        {
            CardProcessor cardProcessor = CardProcessor.Stripe;

            string lowerCase = FormatValue.Replace(processor.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "na": cardProcessor = CardProcessor.NA; break;
                case "stripe": cardProcessor = CardProcessor.Stripe; break;
                default: cardProcessor = CardProcessor.Stripe; break;
            }

            return cardProcessor;
        }

        public static string CardProcessorToString(ProcessorType.CardProcessor cardProcessor)
        {
            string cardProcessorString = "na";

            switch (cardProcessor)
            {
                case CardProcessor.Stripe: cardProcessorString = "stripe"; break;
                default: cardProcessorString = "na"; break;
            }

            return cardProcessorString;
        }

        public static string CardProcessorToFriendlyString(ProcessorType.CardProcessor cardProcessor)
        {
            string cardProcessorString = "NA";

            switch (cardProcessor)
            {
                case CardProcessor.Stripe: cardProcessorString = "Stripe"; break;
                default: cardProcessorString = "NA"; break;
            }

            return cardProcessorString;
        }

        public enum AchProcessor
        {
            NA = -1,
            Stripe = 0,
        }

        public static AchProcessor StringToAchProcessor(string processor)
        {
            AchProcessor achProcessor = AchProcessor.Stripe;

            string lowerCase = FormatValue.Replace(processor.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "na": achProcessor = AchProcessor.NA; break;
                case "stripe": achProcessor = AchProcessor.Stripe; break;
                default: achProcessor = achProcessor = AchProcessor.Stripe; break;
            }

            return achProcessor;
        }

        public static string AchProcessorToString(ProcessorType.AchProcessor achProcessor)
        {
            string achProcessorString = "na";

            switch (achProcessor)
            {
                case AchProcessor.Stripe: achProcessorString = "stripe"; break;
                default: achProcessorString = "na"; break;
            }

            return achProcessorString;
        }

        public static string AchProcessorToFriendlyString(ProcessorType.AchProcessor achProcessor)
        {
            string achProcessorString = "NA";

            switch (achProcessor)
            {
                case AchProcessor.Stripe: achProcessorString = "Stripe"; break;
                default: achProcessorString = "NA"; break;
            }

            return achProcessorString;
        }


        public enum CryptoProcessor
        {
            NA = -1,
            Stripe = 0,
        }

        public static CryptoProcessor StringToCryptoProcessor(string processor)
        {
            CryptoProcessor cryptoProcessor = CryptoProcessor.Stripe;

            string lowerCase = FormatValue.Replace(processor.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "na": cryptoProcessor = CryptoProcessor.NA; break;
                case "stripe": cryptoProcessor = CryptoProcessor.Stripe; break;
                default: cryptoProcessor = CryptoProcessor.Stripe; break;
            }

            return cryptoProcessor;
        }

        public static string CryptoProcessorToString(ProcessorType.CryptoProcessor processor)
        {
            string cryptoProcessor = "na";

            switch (processor)
            {
                case CryptoProcessor.Stripe: cryptoProcessor = "stripe"; break;
                default: cryptoProcessor = "na"; break;
            }

            return cryptoProcessor;
        }

        public static string CryptoProcessorToFriendlyString(ProcessorType.CryptoProcessor processor)
        {
            string cryptoProcessor = "NA";

            switch (processor)
            {
                case CryptoProcessor.Stripe: cryptoProcessor = "Stripe"; break;
                default: cryptoProcessor = "NA"; break;
            }

            return cryptoProcessor;
        }

        public enum VenmoProcessor
        {
            NA = -1,
            Braintree = 0,
        }

        public static VenmoProcessor StringToVenmoProcessor(string processor)
        {
            VenmoProcessor venmoProcessor = VenmoProcessor.Braintree;

            string lowerCase = FormatValue.Replace(processor.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "na": venmoProcessor = VenmoProcessor.NA; break;
                case "venmo": venmoProcessor = VenmoProcessor.Braintree; break;
                default: venmoProcessor = VenmoProcessor.Braintree; break;
            }

            return venmoProcessor;
        }

        public static string VenmoProcessorToString(ProcessorType.VenmoProcessor processor)
        {
            string venmoProcessor = "na";

            switch (processor)
            {
                case VenmoProcessor.Braintree: venmoProcessor = "venmo"; break;
                default: venmoProcessor = "na"; break;
            }

            return venmoProcessor;
        }

        public static string VenmoProcessorToFriendlyString(ProcessorType.VenmoProcessor processor)
        {
            string venmoProcessor = "NA";

            switch (processor)
            {
                case VenmoProcessor.Braintree: venmoProcessor = "venmo"; break;
                default: venmoProcessor = "NA"; break;
            }

            return venmoProcessor;
        }

        public enum PayPalProcessor
        {
            NA = -1,
            Braintree = 0,
            Stripe = 1,
            PayPalCommerce = 2,
        }

        public static PayPalProcessor StringToPayPalProcessor(string processor)
        {
            PayPalProcessor paypalProcessor = PayPalProcessor.Braintree;

            string lowerCase = FormatValue.Replace(processor.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "na": paypalProcessor = PayPalProcessor.NA; break;
                case "briantree": paypalProcessor = PayPalProcessor.Braintree; break;
                default: paypalProcessor = PayPalProcessor.Braintree; break;
            }

            return paypalProcessor;
        }

        public static string PayPalProcessorToString(ProcessorType.PayPalProcessor processor)
        {
            string paypalProcessor = "na";

            switch (processor)
            {
                case PayPalProcessor.Braintree: paypalProcessor = "braintree"; break;
                default: paypalProcessor = "na"; break;
            }

            return paypalProcessor;
        }

        public static string PayPalProcessorToFriendlyString(ProcessorType.PayPalProcessor processor)
        {
            string paypalProcessor = "NA";

            switch (processor)
            {
                case PayPalProcessor.Braintree: paypalProcessor = "paypal"; break;
                default: paypalProcessor = "NA"; break;
            }

            return paypalProcessor;
        }
    }
}
