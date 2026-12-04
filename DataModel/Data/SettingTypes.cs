using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class NotificationType
    {
        public enum Type
        {
            NA = -1,
            PushNotification=0,
            TextNotification=1,
            EmailNotification=2,
            VoiceNotification = 3,
            MessageNotification = 4
        }

        public static Type StringToType(string type)
        {
            Type notificationType = Type.EmailNotification;

            switch (type)
            {
                case "push": notificationType = Type.PushNotification; break;
                case "text": notificationType = Type.TextNotification; break;
                case "email": notificationType = Type.EmailNotification; break;
                case "voice": notificationType = Type.VoiceNotification; break;
                case "messsage": notificationType = Type.MessageNotification; break;
                default: notificationType = Type.EmailNotification; break;
            }

            return notificationType;
        }

        public static string TypeToString(NotificationType.Type notificationType)
        {
            string typeString = "";

            switch (notificationType)
            {
                case Type.PushNotification: typeString = "push"; break;
                case Type.TextNotification: typeString = "text"; break;
                case Type.EmailNotification: typeString = "email"; break;
                case Type.VoiceNotification: typeString = "voice"; break;
                case Type.MessageNotification: typeString = "message"; break;
                default: typeString = ""; break;
            }

            return typeString;
        }
    }

    public class SettingTypes
    {
        public enum SecuritySetting
        {
            SendFundRequirePin=1,
            WithdrawFundRequirePin=2,
            TransferFundRequirePin=3,
            NewDeviceConfirmation=4,
            ForcePasswordChange=5,
            EnableTOTP2FA = 6,
            EnableSMS2FA = 7
        };

        public enum MoneyMovement
        {
            MoneyReceived = 1,
            MoneySent = 2,
            MoneyPaid = 3,
            MoneyRequested = 4,
            MoneyRequestDeclined = 5,
            MoneyDeposited = 6,
            MoneyWithdraw = 7
        }

        public enum NotificationSetting
        {
            PushOnMoneyReceived = 1,
            PushOnMoneySent = 2,
            PushOnPayment = 3,
            TextOnMoneyReceived = 4,
            TextOnMoneySent = 5,
            TextOnPayment = 6,
            EmailOnMoneyReceived = 7,
            EmailOnMoneySent = 8,
            EmailOnDeclinedRequest = 9,
            EmailOnPayment = 10,
            EmailOnMoneyRequested = 11
        };

        public enum FriendsSetting
        {
            Facebook = 1,
            Contact = 2
        };
    }
}
