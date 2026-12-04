using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class RequireActionType
    {
        public enum Type
        {
            None = 0,
            EnableBankTransfer = 1,
            NoPaymentSource = 2,
            FailedPayment = 3,
            FailedBankTransfer = 4,
            NSF = 5,
            SubscriptionSuspended = 6,
            SubscriptionCancelled = 7,
            FailedSchedulePayment = 8,
            UpdateInformation = 9,
            PaymentConfirmation = 10,
            CardExpired = 12,
            PaymentMethod = 13
        }

        public static Type StringToType(string type)
        {
            Type actionType = Type.None;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "none": actionType = Type.None; break;
                case "enable_bank_transfer": actionType = Type.EnableBankTransfer; break;
                case "no_payment_source": actionType = Type.NoPaymentSource; break;
                case "failed_payment": actionType = Type.FailedPayment; break;
                case "failed_bank_transfer": actionType = Type.FailedBankTransfer; break;
                case "nsf": actionType = Type.NSF; break;
                case "subscription_suspended": actionType = Type.SubscriptionSuspended; break;
                case "subscription_cancelled": actionType = Type.SubscriptionCancelled; break;
                case "failed_schedule_payment": actionType = Type.FailedSchedulePayment; break;
                case "update_information": actionType = Type.UpdateInformation; break;
                case "payment_confirmation": actionType = Type.PaymentConfirmation; break;
                case "card_expired": actionType = Type.CardExpired; break;
                case "payment_method": actionType = Type.PaymentMethod; break;
                default: actionType = Type.None; break;
            }

            return actionType;
        }

        public static string TypeToString(Type actionType)
        {
            string typeString = "none";

            switch (actionType)
            {
                case Type.None: typeString = "none"; break;
                case Type.EnableBankTransfer: typeString = "enable_bank_transfer"; break;
                case Type.NoPaymentSource: typeString = "no_payment_source"; break;
                case Type.FailedPayment: typeString = "failed_payment"; break;
                case Type.FailedBankTransfer: typeString = "failed_bank_transfer"; break;
                case Type.NSF: typeString = "nsf"; break;
                case Type.SubscriptionSuspended: typeString = "subscription_suspended"; break;
                case Type.SubscriptionCancelled: typeString = "subscription_cancelled"; break;
                case Type.FailedSchedulePayment: typeString = "failed_schedule_payment"; break;
                case Type.UpdateInformation: typeString = "update_information"; break;
                case Type.PaymentConfirmation: typeString = "payment_confirmation"; break;
                case Type.CardExpired: typeString = "card_expired"; break;
                case Type.PaymentMethod: typeString = "payment_method"; break;
                default: typeString = "none"; break;
            }

            return typeString;
        }
    }
}
